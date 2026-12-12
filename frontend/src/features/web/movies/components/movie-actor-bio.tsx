import { MovieActor } from "../types/movie-types";

const MovieActorBio = ({ actor }: { actor: MovieActor }) => {
  return (
    <div>
        <div>
            {actor.fullName}
        </div>
        <div>
            {actor.photoUrl}
        </div>
    </div>
  )
}

export default MovieActorBio;
