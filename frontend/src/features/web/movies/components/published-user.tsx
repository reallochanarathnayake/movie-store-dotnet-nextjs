import { MovieUser } from "../types/movie-types";

const PublishedUser = ({ user }: { user: MovieUser }) => {
  return (
    <div>
        {user.displayName}
    </div>
  )
}

export default PublishedUser;
