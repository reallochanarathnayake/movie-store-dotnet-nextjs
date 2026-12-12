import { getMovieDetails } from "@/features/web/movies/actions/get-movie-details";
import MovieActors from "@/features/web/movies/components/movie-actors";
import PublishedUser from "@/features/web/movies/components/published-user";
import { Metadata } from "next";

interface MovieDetailsPageProps {
    params: Promise<{ urlSlug: string }>
}

export const generateMetadata = async({ params }: MovieDetailsPageProps): Promise<Metadata> => {
    const { urlSlug } = await params;
    const { data } = await getMovieDetails(urlSlug);

    if (!data) return {
        title: "Movie not found"
    }

    return {
        title: data.title
    }
}

const MovieDetailsPage = async({ params }: MovieDetailsPageProps) => {
    const { urlSlug } = await params;
    const { data, statusCode } = await getMovieDetails(urlSlug);

    if (statusCode === 401) return <div>Unauthorized</div>

    if (!data) return <div>Movie not found</div>

  return (
    <div>
        <div className="flex mt-8 items-center gap-x-2">
            <div className="text-[22px] font-semibold">
                {data.title}
            </div>
            <div className="bg-gray-100 rounded-full text-[11px] font-semibold px-2.5 py-1">
                {data.genre.name}
            </div>
        </div>
        <div className="flex items-center gap-x-2">
            Published By:
            <PublishedUser user={data.user} />
        </div>
        <div>
            Release Year: {data.releaseYear}
        </div>
         <div>
            Runtime Minutes: {data.runtimeMinutes}
        </div>
        <div>
            <div className="mt-8 text-[22px] font-semibold">
                Actors
            </div>
            <MovieActors actors={data.actors} />
        </div>
    </div>
  )
}

export default MovieDetailsPage;
