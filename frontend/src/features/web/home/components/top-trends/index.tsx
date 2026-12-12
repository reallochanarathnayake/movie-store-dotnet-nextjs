import TrendingMovieList from "./trending-movie-list";

const TopTrends = () => {
  return (
    <div className="mt-6 flex flex-col gap-y-4">
        <div className="text-[24px] font-semibold">
            Top Trends
        </div>
        <TrendingMovieList />
    </div>
  )
}

export default TopTrends;
