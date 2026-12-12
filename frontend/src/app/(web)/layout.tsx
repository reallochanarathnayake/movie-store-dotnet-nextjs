import Navbar from "@/features/web/layout/navbar";

const WebLayout = ({ children }: { children: React.ReactNode }) => {
  return (
    <div>
        <Navbar />
        {children}
    </div>
  )
}

export default WebLayout;
