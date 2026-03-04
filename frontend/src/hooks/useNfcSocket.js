import { useEffect, useState, useRef } from "react";

export function useNfcSocket() {
  const [status, setStatus] = useState("disconnected");
  const [tagData, setTagData] = useState(null);

  const socketRef = useRef(null);
  const reconnectTimeout = useRef(null);

  const connect = () => {
    setStatus("connecting");

    const socket = new WebSocket("ws://localhost:5000");
    socketRef.current = socket;

    socket.onopen = () => {
      console.log("WebSocket connected");
      setStatus("connected");
    };

    socket.onmessage = (event) => {
      try {
        const msg = JSON.parse(event.data);
        if (msg.status === "connected") {
          console.log("Backend says connected");
        } else {
          setTagData(msg);
        }
        console.log("Data: ", msg);
      } catch {
        console.warn("Invalid WebSocket message", event.data);
      }
    };

    socket.onerror = (err) => {
      console.error("WebSocket error", err);
      setStatus("error");
    };

    socket.onclose = () => {
      console.log("WebSocket closed");
      setStatus("disconnected");

      // Retry connecting after 1 second
      reconnectTimeout.current = setTimeout(() => {
        console.log("Attempting to reconnect...");
        connect();
      }, 1000);
    };
  };

  useEffect(() => {
    connect();

    return () => {
      if (reconnectTimeout.current) clearTimeout(reconnectTimeout.current);
      if (socketRef.current) socketRef.current.close();
    };
  }, []);

  return { status, tagData };
}
