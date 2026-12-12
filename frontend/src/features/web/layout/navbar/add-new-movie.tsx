"use client"

import { Button } from "@/features/common/components/shadcn/button";
import AddMovieModal from "../../movies/components/modals/add-movie-modal";
import { Plus } from "lucide-react";

const AddNewMovie = () => {
  return (
    <AddMovieModal>
        <Button className="h-10 px-4">
            <Plus />
            Add new movie
        </Button>
    </AddMovieModal>
  )
}

export default AddNewMovie;
