import { createApp } from "vue";
import "./style.css";
import { createRouter, createWebHistory } from "vue-router";
import { createPinia } from "pinia";
import ElementPlus from "element-plus";
import "element-plus/dist/index.css";
import * as ElementPlusIconsVue from "@element-plus/icons-vue";

import App from "./App.vue";
import Homepage from "./components/Homepage.vue";
import Login from "./components/Login.vue";
import Dashboard from "./components/Dashboard.vue";
import UserInformation from "./components/UserInformation.vue";
import ManageAlert from "./components/ManageAlert.vue";
import Events from "./components/Events.vue";
import ColocationRack from "./components/ColocationRack.vue";
import ColocationPackage from "./components/ColocationPackage.vue";
import BandwidthRack from "./components/BandwidthRack.vue";
import BandwidthPackage from "./components/BandwidthPackage.vue";
import axios from "axios";
import { useTaskStore } from "./Stores/TaskStore.js";
const pinia = createPinia();
const app = createApp(App);
const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", component: Homepage },
    { path: "/Login", component: Login },
    { path: "/Dashboard", component: Dashboard },
    { path: "/UserInformation", component: UserInformation },
    { path: "/ManageAlert", component: ManageAlert },
    { path: "/Events", component: Events },
    { path: "/Management/Colocation", component: ColocationRack },
    {
      path: "/Management/Colocation/:id",
      name: "ColocationPackage",
      component: ColocationPackage,
      props: (route)=> ({
        id: route.params.id,
      }),
    },
    { path: "/Management/Bandwidth", component: BandwidthRack },
    {
      path: "/Management/Bandwidth/:id",
      name: "BandwidthPackage",
      component: BandwidthPackage,
      props: (route)=> ({
        id: route.params.id,
      }),
    },
  ],
});

app.use(router);
app.use(pinia);
app.use(ElementPlus);
const taskStore = useTaskStore();
axios.interceptors.request.use((config) => {
    if (taskStore.token) {
      config.headers.Authorization = `Bearer ${taskStore.token}`;
    }
    return config;
  });

for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component);
}
app.mount("#app");
