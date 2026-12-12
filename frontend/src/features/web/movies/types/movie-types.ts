export type MovieListItem = {
    id: string;
    title: string;
    urlSlug: string;
    userName: string;
    releaseYear: number;
    runtimeMinutes: number;
    postUrl: string | null;
}

export type MovieDetails = {
    id: string;
    title: string;
    urlSlug: string;
    user: MovieUser;
    genre: MovieGenre;
    userName: string;
    releaseYear: number;
    runtimeMinutes: number;
    postUrl: string | null;
    actors: MovieActor[];
}

export type MovieUser = {
    id: string;
    displayName: string;
    avatarUrl: string | null;
}

export type MovieGenre = {
    id: string;
    name: string;
    urlSlug: string;
}

export type MovieActor = {
    id: string;
    fullName: string;
    nationality: string | null;
    photoUrl: string | null;
}
