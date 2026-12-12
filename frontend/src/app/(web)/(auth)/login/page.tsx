"use client"

import { signIn } from "next-auth/react";
import { useEffect } from "react";

const LoginPage = () => {
    useEffect(() => {
        window.history.replaceState(null, "", "/");

        signIn("keycloak", {
            redirect: true,
            redirectTo: "/dashboard"
        });
    }, []);
  
    return null;
}

export default LoginPage;
