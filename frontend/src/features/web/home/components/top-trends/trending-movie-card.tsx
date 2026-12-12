import { MovieListItem } from "@/features/web/movies/types/movie-types";
import Link from "next/link";

const TrendingMovieCard = ({ movie }: { movie: MovieListItem }) => {
  return (
    <Link
        href={`/movies/${movie.urlSlug}`}
        prefetch={false}
    >
        <div className="border h-full hover:bg-gray-100 p-2">
            <div>
                {movie.title}
            </div>
            <div className="text-[12px] text-gray-700">
                Publishd By: {movie.userName}
            </div>
        </div>
    </Link>
  )
}

export default TrendingMovieCard;
