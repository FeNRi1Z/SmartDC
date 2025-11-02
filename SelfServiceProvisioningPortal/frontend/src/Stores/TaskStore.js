import { defineStore } from "pinia";

export const useTaskStore = defineStore("taskStore",
    {
        state: () => ({
            token: localStorage.getItem("token"),
            isLoggedIn: !!localStorage.getItem("token"),
        }),
        actions:{
            setToken(newToken)
            {
                this.token = newToken;
                this.isLoggedIn = true;
                localStorage.setItem("token", newToken);
            },
            clearToken()
            {
                this.token = null;
                this.isLoggedIn = false;
                localStorage.removeItem("token");
            }
        }
    }
)