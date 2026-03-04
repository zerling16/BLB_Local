import React from "react";
import { usePageManager } from "../hooks/usePageManager";
import { NfcContext } from "./NfcContext";

export const NfcProvider = ({ children }) => {
  // Grab all the state and functions from your current hook
  const pageManager = usePageManager();

  return (
    <NfcContext.Provider value={pageManager}>{children}</NfcContext.Provider>
  );
};
