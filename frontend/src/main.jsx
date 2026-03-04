import App from "./App.jsx";
import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import { NfcProvider } from "./context/NfcProvider";

ReactDOM.createRoot(document.getElementById("root")).render(
  <BrowserRouter>
    <NfcProvider>
      <App />
    </NfcProvider>
  </BrowserRouter>,
);
