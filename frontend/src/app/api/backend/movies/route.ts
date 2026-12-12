
import { NextResponse } from "next/server";

const API_URL = process.env.API_BASE_URL;

export async function GET() {
    try {
        const response = await fetch(`${API_URL}/api/movies`, {
            method: "GET",
            headers: {
                "Content-Type": "application/json"
            },
            cache: "no-store",
        });

        const data = await response.json();

        return NextResponse.json(data, {
            status: response.status,
        });

    } catch (error) {
        console.error("GET Movies Error:", error);

        return NextResponse.json(
            { message: "Failed to fetch movies" },
            { status: 500 }
        );
    }
}
