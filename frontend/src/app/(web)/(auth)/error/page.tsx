import { auth } from "@/auth";
import { redirect } from "next/navigation";

export default async function AuthErrorPage() {
    const session = await auth();

    if (session?.user) {
        redirect("/dashboard");
    }

    redirect("/login");
}
