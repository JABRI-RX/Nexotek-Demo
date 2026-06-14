import { Box, Button } from "@mui/material";
import { Outlet } from "react-router-dom";
import Header from "./Header";
import Sidebar from "./Sidebar";
import { useState } from "react";

function Home() {
    const [selectedGroups, setSelectedGroups] = useState<string | null>(null);
    return (
        <Box sx={{ display: "flex", height: "100vh" }}>
            <Box
                sx={{
                    width: 280,
                    borderRight: "1px solid #ddd",
                    p: 2
                }}
            >
                <Sidebar onSelectedGroup={setSelectedGroups} />
            </Box>

            <Box sx={{ flex: 1 }}>
                <Header />

                <Box sx={{ p: 2 }}>
                    <Outlet context={{ selectedGroups }} />
                </Box>
            </Box>
        </Box>
    );
}

export default Home;