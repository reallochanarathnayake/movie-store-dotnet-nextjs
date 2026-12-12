import { auth, oidc } from "@/auth";
import { getAuthTokens } from "@/lib/auth/get-auth-token";
import { redirect } from "next/navigation";

const AUTH_KEYCLOAK_ID = process.env.AUTH_KEYCLOAK_ID!;
const AUTH_KEYCLOAK_SECRET = process.env.AUTH_KEYCLOAK_SECRET!;

export async function POST() {
    const session = await auth();
    
    try {
        // if refresh token present, try to revoke it using keycloak api
        if (session?.refreshToken) {
            try {
                const response = await fetch(`${oidc}/revoke`, {
                    method: "POST",
                    headers: { "Content-Type": "application/x-www-form-urlencoded" },
                    body: new URLSearchParams({
                        client_id: AUTH_KEYCLOAK_ID,
                        client_secret: AUTH_KEYCLOAK_SECRET,
                        token: session.refreshToken,
                        token_type_hint: "refresh_token"
                    }),
                    signal: AbortSignal.timeout(3000),
                });

                if (!response.ok) {
                    console.error(
                        "Keycloak revocation failed:",
                        response.status
                    );
                }
            } catch (error) {
                console.log("refresh token revocation failed", error);
            }
        }
    } catch (error) {
        return Response.json(
            undefined,
            { status: 200 }
        );
    }
    
    // setup keycloak logout session configurations
    const url = new URL(`${oidc}/logout`);

    // add keycloak id to url search aparms
    url.searchParams.set("client_id", AUTH_KEYCLOAK_ID);
    
    // add id token to the url search parameters
    if (session?.idToken) {
        url.searchParams.set(
            "id_token_hint",
            session.idToken
        );
    }

    // set redirect url after the logout, add redierct url to keycloak console configuration.
    url.searchParams.set("post_logout_redirect_uri", `${process.env.NEXT_PUBLIC_APP_URL}`);

    // redirect keycloak logout url for the browser
    return Response.json({
        logoutUrl: url.toString(),
    });
}
