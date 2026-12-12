import { actionRequest } from "@/features/common/utils/action-client"
import { MovieDetails } from "../types/movie-types"
import { cookies } from "next/headers";

export const getMovieDetails = async(urlSlug: string) => {
    const cookieStore = await cookies();

    return await actionRequest<MovieDetails>({
        endpoint: `/movies/${urlSlug}`,
        errorMessage: "Movie not found",
        options: {
            headers: {
                Cookie: cookieStore.toString(),
            },
        }
    })
}
