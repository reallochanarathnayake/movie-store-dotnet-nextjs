"use client"

import { useGetMovieListQuery } from "@/features/web/movies/queries/get-movie-list-query";
import TrendingMovieCard from "./trending-movie-card";

const TrendingMovieList = () => {
    const { data, isLoading } = useGetMovieListQuery();

    if (isLoading) return <div>Loading...</div>

  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-2">
        {data?.map((movie) => (
            <TrendingMovieCard
                movie={movie}
                key={movie.id}
            />
        ))}
    </div>
  )
}

export default TrendingMovieList;
