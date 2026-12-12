import { NextResponse } from "next/server";
import { auth as proxy } from "./auth"
import { isProtectedRoute } from "./lib/routes";

export default proxy((req) => {
    // if token rotation failed, redirct user into the logout page
    // and it will remove the authjs session cookie form the browser
    if (req.auth?.error === "RotateTokenError") {
        // when refresh failed when visit to aa private route it will redirect to logout page
        if (isProtectedRoute(req.nextUrl.pathname)) {
            return NextResponse.redirect(
                new URL("/logout", req.nextUrl));
        }
    }
});

export const config = {
    matcher: [
        // Run proxy.ts for all routes except static assets, auth callbacks, login
        "/((?!api/auth(?:/|$)|_next/static|_next/image|favicon\\.ico$|login(?:/|$)).*)"
    ]
}
