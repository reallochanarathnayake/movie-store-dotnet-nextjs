"use client"

import { Button } from "@/features/common/components/shadcn/button";
import { signOut } from "next-auth/react";
import Link from "next/link";
import { useEffect } from "react";

const LogoutPage = () => {
    useEffect(() => {
        async function logout() {
            try {
                // remove keycloak session and revoke refresh token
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

                // clear local auth js session cookie anyway.
                await signOut({ redirect: false });

                window.location.assign("/");
            }
        }

        void logout();
    }, []);

  return (
    <div className="flex flex-col mt-16 items-center">
        <div className="flex flex-col gap-y-3 text-center mt-24">
            <div className="flex justify-center">
                <div
                    role="status"
                    aria-label="Loading"
                    className={`size-8 animate-spin rounded-full border-[3px] border-zinc-300 border-t-zinc-900 motion-reduce:animate-none motion-reduce:border-zinc-900`}
                />
            </div>
            <div className="text-[24px] mt-2 font-semibold">
                Signing you out…
            </div>
            <div className="text-[16px] text-gray-600 max-w-124">
                Your session has expired. Please sign in again to continue. You’ll be taken to the home page automatically.
            </div>
            <div className="flex items-center justify-center text-[13px] mt-36 text-gray-600 gap-x-1">
                Take too long?
                <Link href={"/"}>
                    <Button
                        variant={"link"}
                        className="underline cursor-pointer px-0 font-medium"
                    >
                        Go to home
                    </Button>
                </Link>
            </div>
        </div>
    </div>
  )
}

export default LogoutPage;
