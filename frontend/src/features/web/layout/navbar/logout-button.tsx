"use client"

import { Button } from "@/features/common/components/shadcn/button";
import { signOut } from "next-auth/react";
import { useState } from "react";

const LogoutButton = () => {
    const [isLoading, setIsLoading] = useState(false);
    
    const handleAuthLogout = async() => {
        setIsLoading(true);

        try {
            const response = await fetch("http://localhost:3000/api/identity/signout", {
                method: "POST",
            });

            if (!response.ok) {
                throw new Error("Logout preparation failed");
            }

            const { logoutUrl } = await response.json();

            await signOut({ redirect: false });

            window.location.assign(logoutUrl);

        } catch (error) {
            console.error("Logout failed:", error);

            // Fallback: clear local Auth.js session anyway.
            await signOut({ redirect: false });

            window.location.assign("/");
        }
    }

  return (
    <Button
        disabled={isLoading}
        onClick={() => handleAuthLogout()}
        className="h-10 px-4"
    >
        Logout
    </Button>
  )
}

export default LogoutButton;
