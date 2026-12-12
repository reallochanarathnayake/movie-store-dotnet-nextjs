import { MovieActor } from "../types/movie-types";
import MovieActorBio from "./movie-actor-bio";

const MovieActors = ({ actors }: { actors: MovieActor[] }) => {
  return (
    <div>
        {actors?.map((actor) => (
            <MovieActorBio
                key={actor.id}
                actor={actor}
            />
        ))}
    </div>
  )
}

export default MovieActors;
