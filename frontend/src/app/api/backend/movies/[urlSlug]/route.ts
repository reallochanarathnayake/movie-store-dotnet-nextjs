import { auth } from "@/auth";
import { NextResponse } from "next/server";

const API_URL = process.env.API_BASE_URL;

export async function GET(
    req: Request,
    { params }: { params: Promise<{ urlSlug: string }> }
) {
    try {
        const { urlSlug } = await params;
        const session = await auth();
        
        const accessToken = session?.accessToken;

        if (!accessToken) {
            return NextResponse.json(
                { message: "Unauthorized" },
                { status: 401 }
            );
        }

        const response = await fetch(`${API_URL}/api/movies/${urlSlug}`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${accessToken}`
            },
            cache: "no-store",
        });

        const data = await response.json();

        return NextResponse.json(data, {
            status: response.status,
        });

    } catch (error) {
        console.error("GET Movie details Error:", error);

        return NextResponse.json(
            { message: "Failed to fetch the movie details" },
            { status: 500 }
        );
    }
}
