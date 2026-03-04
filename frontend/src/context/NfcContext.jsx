import { createContext, useContext } from "react";

export const NfcContext = createContext(null);

export const useNfc = () => {
  const context = useContext(NfcContext);
  if (!context) {
    throw new Error("useNfc must be used within a NfcProvider");
  }
  return context;
};
