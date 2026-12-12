import NextAuth from "next-auth";
import { JWT } from "next-auth/jwt";
import Keycloak from "next-auth/providers/keycloak";

export const oidc = `${process.env.AUTH_KEYCLOAK_ISSUER}/protocol/openid-connect`;

// keycloak issuer url. ex: http://localhost:8080/realms/moviestore
const AUTH_KEYCLOAK_ISSUER = process.env.AUTH_KEYCLOAK_ISSUER;

// force to refresh tokens before 30 seconds the expiration of the access token
const REFRESH_BUFFER = 30 * 1000;

async function triggerLazyProfileCreation(accessToken: string): Promise<void> {
  try {
    
  } catch {
    
  }
}

// auth js configuration
export const { auth, handlers, signIn, signOut } = NextAuth({
    trustHost: true,
    providers: [
        Keycloak
    ],
    pages: {
        signIn: "/login",
        error: "/error"
    },
    callbacks: {
        // token represent the data that will include in the encrypted auth js session cookie
        // account contains user account info and tokens that returned during sign in
        async jwt({ token, account }) {
            if (account) {
                const newToken = {
                    ...token,
                    // access token will send via api requests inside
                    // authorization headers to the backend to identitfy users
                    // lifetime: 5 minutes
                    accessToken: account.access_token,
                    // refresh token will be use to issue new tokens when the case of
                    // access token is expired
                    // lifetime: 30 minutes
                    refreshToken: account.refresh_token,
                    // expires at represents the access token lifetime
                    expiresAt: account.expires_at,
                    // store id token to use when user need to be logout
                    idToken: account.id_token
                };

                void triggerLazyProfileCreation(account.access_token!);

                // these returned data will store in the session cookie
                return newToken;
            }

            // check access token expired or not. if not expired return old tokens
            if (Date.now() < (token.expiresAt as number) * 1000 - REFRESH_BUFFER) {
                return token;
            }

            // if access token expired, rotate tokens using the refresh token
            return await rotateTokens(token);
        },

        // session data will expose via api/auth/session
        // token will include the data which excrypted inside in the auth js session cookie
        // token result comes out to this session callback through the jwt callback
        // it means if you call api/auth/session if will also trigger the jwt callback too
        // in here we inlcude sensitive tokens to the get session result, so we need to carefull
        // to only call this in server components or any other operation than only runs in the server side
        session({ session, token }) {
            session.accessToken = token.accessToken as string;
            session.refreshToken = token.refreshToken as string;
            session.idToken = token.idToken as string;

            if (token.error) {
                session.error = token.error as string;
            }

            return session;
        }
    }
});

// when access token is expired, this function can be use to rotate tokens using the refresh token
async function rotateTokens(token: JWT) : Promise<JWT> {
    const tokenEndpoint = `${AUTH_KEYCLOAK_ISSUER}/protocol/openid-connect/token`;

    try {
        // request to the keycloak api to refresh tokens
        const response = await fetch(tokenEndpoint, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            body: new URLSearchParams({
                grant_type: "refresh_token",
                client_id: process.env.AUTH_KEYCLOAK_ID!,
                client_secret: process.env.AUTH_KEYCLOAK_SECRET!,
                refresh_token: token.refreshToken as string
            })
        });

        // extract the json body of the keycloak rotation response
        const refreshed = await response.json();

        if (!response.ok) {
            throw refreshed;
        }

        // return new tokens and related data
        return {
            ...token,
            accessToken: refreshed.access_token,
            refreshToken: refreshed?.refresh_token ?? token.refreshToken,
            expiresAt: Math.floor(Date.now() / 1000) + refreshed.expires_in,
            idToken: refreshed?.id_token ?? token.idToken,
            error: undefined
        }
    } catch (error) {
        // rotate token error means refresh token is invalid or expired.
        return {
            ...token,
            error: "RotateTokenError"
        }
    }
}
