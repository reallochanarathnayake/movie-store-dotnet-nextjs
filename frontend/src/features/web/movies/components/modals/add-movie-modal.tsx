"use client"

import { Dialog, DialogTrigger } from "@/features/common/components/shadcn/dialog";
import { useState } from "react";

interface AddMovieModalProps {
    children: React.ReactElement;
}

const AddMovieModal = ({
    children
}: AddMovieModalProps) => {
  const [isOpen, setIsOpen] = useState(false);

  return (
    <Dialog open={isOpen} onOpenChange={setIsOpen}>
        <DialogTrigger render={children} />
        
    </Dialog>
  )
}

export default AddMovieModal;
