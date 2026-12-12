import { auth } from "@/auth";
import { redirect } from "next/navigation";

const Dashboard = async() => {
    const session = await auth();

    if (!session) return redirect("/");

  return (
    <div className="mt-8">
        <div className="text-[24px] font-semibold">
            Welcome, {session?.user?.name}
        </div>
        <div className="break-all">
          {session?.accessToken}
        </div>
    </div>
  )
}

export default Dashboard;
