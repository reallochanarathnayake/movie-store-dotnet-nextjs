import { axiosClient } from "@/services/http/axios-client"
import { useQuery } from "@tanstack/react-query"
import { MovieListItem } from "../types/movie-types";

export const useGetMovieListQuery = () => {
    return useQuery<MovieListItem[]>({
        queryKey: ["movies"],
        queryFn: async() => {
            const res = await axiosClient.get("/movies");
            return res.data;
        }
    })
}
