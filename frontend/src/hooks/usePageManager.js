// src/hooks/usePageManager.js
import { useEffect, useState } from "react";
import { useNfcSocket } from "./useNfcSocket";

export function usePageManager() {
  const { status, tagData } = useNfcSocket();
  const [page, setPage] = useState("Home"); // default page

  // Handle card-based page changes
  useEffect(() => {
    if (!tagData) return;

    const objID = tagData?.Data?.["Object ID:"];
    if (!objID) return;
    console.log(objID);

    if (objID) {
      if (objID.startsWith("MUSI")) setPage("Music");
      else if (objID.startsWith("STOR")) setPage("Story");
      else if (objID.startsWith("GAME")) setPage("Game");
      else if (objID.startsWith("VIDE")) setPage("Video");
      else if (objID.startsWith("BOOK")) setPage("Book");
      // otherwise, ignore and handle as "book data" later
    }
  }, [tagData]);

  // // Handle manual keyboard page changes
  // useEffect(() => {
  //   const handleKey = (e) => {
  //     switch (e.key.toLowerCase()) {
  //       case "s":
  //         setPage("Story");
  //         break;
  //       case "m":
  //         setPage("Music");
  //         break;
  //       case "g":
  //         setPage("Game");
  //         break;
  //       case "v":
  //         setPage("Video");
  //         break;
  //       case "b":
  //         setPage("Book");
  //         break;
  //       default:
  //         break;
  //     }
  //   };

  //   window.addEventListener("keydown", handleKey);
  //   return () => window.removeEventListener("keydown", handleKey);
  // }, []);

  return { page, setPage, nfcStatus: status, tagData };
}
