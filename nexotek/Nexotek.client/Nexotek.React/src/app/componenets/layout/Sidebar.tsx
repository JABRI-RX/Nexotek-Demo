import { Button, Drawer, TextField, Typography } from "@mui/material";
import { SimpleTreeView, TreeItem } from "@mui/x-tree-view";
import { useEffect, useState } from "react";
import type { ListGroupInfo } from "../../models/ListGroupInfo";
import api from "../../services/api";

interface SidebarProps {
    onSelectedGroup: (groupId: string | null) => void;
}
function Sidebar({ onSelectedGroup }: SidebarProps) {
    const [group, setGroup] = useState<ListGroupInfo[]>([]);
    const [error, setError] = useState("");
    const [lastSelectedItem, setLastSelectedItem] = useState<string | null>(
        null,
    );
    const getElement = (group: ListGroupInfo | undefined) => {
        if (group == undefined) {
            return;
        }
        console.log(group.children.length);
        const elements = group.children;
        return elements.map((element: ListGroupInfo) => {
            if (element.children.length == 0) {
                return (<TreeItem itemId={String(element.id)} label={element.name} />)
            }
            else {
                return (<TreeItem itemId={String(element.id)} label={element.name} >
                    {getElement(element)}
                </TreeItem>)
            }
        });
    }


    useEffect(() => {
        const fetchGroups = async () => {
            try {
                const response = await api.get<ListGroupInfo[]>("/User/groupfilter")
                setGroup(response.data);
                console.log(group);


            }
            catch (error: any) {
                setError("I think he is down ");
                window.alert("ff")
            }

        }
        fetchGroups();
    }, []);
    const handleItemSelectionToggle = (
        event: React.SyntheticEvent | null,
        itemId: string,
        isSelected: boolean,
    ) => {
        if (isSelected) {
            setLastSelectedItem(itemId);
            onSelectedGroup(itemId);
        }
    };

    return (
        <div>
            <TextField size="small" sx={{ p: -1 }} placeholder="Search"></TextField>
            <Typography>
                {lastSelectedItem == null
                    ? 'No item selection recorded'
                    : `Last selected item: ${lastSelectedItem}`}
            </Typography>
            <Button variant="contained" sx={{ marginTop: "1rem", width: "100%" }}>Deleslect All</Button>
            <SimpleTreeView checkboxSelection onItemSelectionToggle={handleItemSelectionToggle}>
                {group ? getElement(group[0] ?? undefined) : "gorup s empty"}
            </SimpleTreeView>
            <p>{error}</p>
        </div>

    );
}

export default Sidebar;