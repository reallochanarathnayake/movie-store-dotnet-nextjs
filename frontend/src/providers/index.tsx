"use client"

import { ReactNode } from "react";
import ReactQueryProvider from "./react-query-provider";
import { NuqsAdapter } from 'nuqs/adapters/next/app'
import TopLoader from "nextjs-toploader";

const Providers = ({ children }: { children: ReactNode }) => {
  return (
    <ReactQueryProvider>
      <NuqsAdapter>
      <TopLoader
        showSpinner={false}
        color="black"
      />
        {children}
      </NuqsAdapter>
    </ReactQueryProvider>
  )
}

export default Providers;
