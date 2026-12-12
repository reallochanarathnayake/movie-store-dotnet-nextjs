import { useMutation, useQueryClient } from "@tanstack/react-query"
import { CreateMovieRequest } from "../validations/movie-validations"
import { axiosClient } from "@/services/http/axios-client"

export const CreateMovieMutation = () => {
    const queryClient = useQueryClient();
    
    return useMutation<
        any,
        Error,
        CreateMovieRequest
    >({
        mutationFn: async(data) => {
            const response = await axiosClient.post("/movies", data);
            return response.data;
        },
        onSuccess: () => {
            queryClient.invalidateQueries({
                queryKey: ["movies"]
            });
        },
    })
}
