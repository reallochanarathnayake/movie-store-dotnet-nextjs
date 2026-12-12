import { Suspense } from "react";
import UserProfile from "./user-profile";
import Logo from "./logo";

const Navbar = () => {
  return (
    <div className="bg-white flex items-center border-b h-18">
      <div className="w-full max-w-6xl mx-auto px-4 flex items-center justify-between">
        <Logo />
        <Suspense>
          <UserProfile />
        </Suspense>
      </div>
    </div>
  )
}

export default Navbar;
