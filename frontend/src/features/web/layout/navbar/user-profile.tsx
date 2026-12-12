import { auth } from "@/auth";
import { Button } from "@/features/common/components/shadcn/button";
import Link from "next/link";
import LogoutButton from "./logout-button";
import AddNewMovie from "./add-new-movie";

const UserProfile = async() => {
  const session = await auth();

  if (!session) return (
    <div className="flex items-center gap-x-4">
      <Link href={"/login"}>
        <Button variant={"link"} className="h-10 cursor-pointer">
          Login
        </Button>
      </Link>
      <Link href={"/login"}>
        <Button className="h-10 cursor-pointer">
          Create Account
        </Button>
      </Link>
    </div>
  );

  return (
    <div className="flex items-center gap-x-6">
      <AddNewMovie />
      <Link href={"/dashboard"}>
        <div className="font-semibold text-gray-600">
          {session.user?.name}
        </div>
      </Link>
      <LogoutButton />
    </div>
  )
}

export default UserProfile;
