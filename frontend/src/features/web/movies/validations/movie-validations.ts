import z from "zod";

export const createMovieSchema = z.object({
    title: z
        .string()
        .min(1, {
            error: "Movie title is required",
        })
        .max(200, {
            error: "Movie title cannot exceed 200 characters",
        })
    ,
    genreId: z
        .string()
        .min(1, {
            error: "Genre is required",
        })
    ,
    releaseYear: z
        .number()
        .int()
        .min(1888, {
            error: "Release year must be at least 1888",
        })
        .max(new Date().getUTCFullYear() + 5, {
            error: "Release year cannot be more than 5 years in the future",
        })
    ,
    runtimeMinutes: z
        .number()
        .int()
        .gt(0, {
            error: "Runtime must be greater than 0",
        })
        .max(6000, {
            error: "Runtime cannot exceed 6000 minutes",
        })
    ,
    posterUrl: z
        .string()
        .max(2048, {
            error: "Poster Url cannot exceed 2048 characters",
        })
        .nullable()
        .optional(),
});

export type CreateMovieRequest = z.infer<typeof createMovieSchema>;
