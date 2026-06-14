import { DataGrid } from "@mui/x-data-grid";
import { Box, Button, Stack, TextField } from "@mui/material";
import { useEffect, useState } from "react";
import api from "../services/api";
import type { ListUserInfo } from "../models/ListUserInfo";
import { useOutletContext } from "react-router";

const columns = [
    { field: "firstName", headerName: "First Name", flex: 1 },
    { field: "lastName", headerName: "Last Name", flex: 1 },
    { field: "pbxLogin", headerName: "PBX Login", flex: 1 },
    { field: "domainLogin", headerName: "Domain Login", flex: 1 },
    { field: "intNo", headerName: "Internal No", flex: 1 },
    { field: "ddiNo", headerName: "DDI No", flex: 1 },
    { field: "remoteNo", headerName: "Remote No", flex: 1 },
    { field: "account", headerName: "Account", flex: 1 },
    { field: "token", headerName: "Token", flex: 1.5 },
    { field: "groupName", headerName: "Group", flex: 1 }
];

function Users() {
    const [users, setUsers] = useState<ListUserInfo[]>([]);
    const { selectedGroups } = useOutletContext();
    useEffect(() => {

        const fetchUsers = async () => {
            try {
                const response = await api.get<ListUserInfo[]>(`/User/filter?groupId=${selectedGroups ?? ""}`)
                setUsers(response.data)
            }
            catch (err: any) {

            }
        }
        fetchUsers();
    }, [selectedGroups]);

    return (
        <Box>
            <Stack
                direction="row"
                spacing={2}
                sx={{ mb: 2 }}
            >
                <TextField
                    label="Search users"
                    size="small"
                />

                <Button variant="contained">
                    Add User
                </Button>
            </Stack>

            <DataGrid
                rows={users}
                columns={columns}
                pageSizeOptions={[5, 10]}
            />
        </Box>
    );
}

export default Users;