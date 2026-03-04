import { useState, useEffect } from "react";
import BLB_Block from "./assets/BLB_Block.jpg";
import BLB_ButterFly from "./assets/BLB_ButterFly.png";
import BLB_Logo from "./assets/BLB_Logo.png";
import { useNfcSocket } from "./hooks/useNfcSocket";
import "./App.css";
import React from "react";
import { usePageManager } from "./hooks/usePageManager";
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
  useNavigate,
} from "react-router-dom";

import Music from "./pages/Music";
import Story from "./pages/Story";
import Game from "./pages/Game";
import Video from "./pages/Video";
import Book from "./pages/Book";

const PAGE_TO_ROUTE = {
  Music: "/music",
  Story: "/story",
  Game: "/game",
  Video: "/video",
  Book: "/book",
};

const KEY_TO_ROUTE = {
  m: "/music",
  s: "/story",
  g: "/game",
  v: "/video",
  b: "/book",
};

function App() {
  const [count, setCount] = useState(0);
  const { page, nfcStatus, tagData } = usePageManager();

  const navigate = useNavigate();

  useEffect(() => {
    console.log("Page changed:", page);
    const route = PAGE_TO_ROUTE[page];

    if (!route) {
      console.warn("No route mapped for page:", page);
      return;
    }

    navigate(route);
  }, [page, navigate]);

  useEffect(() => {
    const handleKeyDown = (e) => {
      // Ignore typing in inputs/textareas
      if (
        e.target.tagName === "INPUT" ||
        e.target.tagName === "TEXTAREA" ||
        e.target.isContentEditable
      ) {
        return;
      }

      const key = e.key.toLowerCase();
      const route = KEY_TO_ROUTE[key];

      if (route) {
        e.preventDefault();
        navigate(route);
      }
    };

    window.addEventListener("keydown", handleKeyDown);

    return () => {
      window.removeEventListener("keydown", handleKeyDown);
    };
  }, [navigate]);

  return (
    <div>
      <div>
        <img src={BLB_Logo} className="logo react" alt="React logo" />
        <img src={BLB_Block} className="logo react" alt="Block logo" />
        <img src={BLB_ButterFly} className="logo react" alt="Butterfly logo" />
      </div>

      <div style={{ padding: 20 }}>
        <h1>Current Page: {page}</h1>
        <p>NFC Status: {nfcStatus}</p>

        {!tagData && <p>Waiting for tag...</p>}
        {tagData && <pre>{JSON.stringify(tagData, null, 2)}</pre>}
      </div>

      <Routes>
        <Route path="/" element={<Navigate to="/music" />} />
        <Route path="/music" element={<Music />} />
        <Route path="/story" element={<Story />} />
        <Route path="/game" element={<Game />} />
        <Route path="/video" element={<Video />} />
        <Route path="/book" element={<Book />} />
      </Routes>
    </div>
  );
}

export default App;
