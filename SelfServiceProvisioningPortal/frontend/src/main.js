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
import { ElNotification } from "element-plus";
function handleLogOut()
{
  localStorage.removeItem("token");
  ElNotification({
    title: "Token Expired",
    message: "Please Log in Again",
    type: "warning"
  })
  router.replace("/Login")
}
const pinia = createPinia();
const app = createApp(App);
const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: "/", component: Homepage },
    { path: "/Login", component: Login },
    { path: "/Dashboard", component: Dashboard, meta: { requiresAuth: true }},
    { path: "/UserInformation", component: UserInformation, meta: { requiresAuth: true }},
    { path: "/ManageAlert", component: ManageAlert, meta: { requiresAuth: true }},
    { path: "/Events", component: Events, meta: { requiresAuth: true }},
    { path: "/Management/Colocation", component: ColocationRack, meta: { requiresAuth: true }},
    {
      path: "/Management/Colocation/:id",
      name: "ColocationPackage",
      component: ColocationPackage,
      props: (route)=> ({
        id: route.params.id,
        status: route.query.status
      }),
      meta: { requiresAuth: true }
    },
    { path: "/Management/Bandwidth", component: BandwidthRack, meta: { requiresAuth: true } },
    {
      path: "/Management/Bandwidth/:id",
      name: "BandwidthPackage",
      component: BandwidthPackage,
      props: (route)=> ({
        id: route.params.id,
        status: route.query.status
      }),
      meta: { requiresAuth: true }
    },
    {
      path: '/:pathMatch(.*)*', 
      redirect: '/Login' 
    }
  ],
});
router.beforeEach((to, from, next) => {
  // 1. เช็คว่าหน้านั้นต้องการการล็อกอินหรือไม่?
  const requiresAuth = to.matched.some(record => record.meta.requiresAuth);

  // 2. เช็คว่ามี Token หรือสถานะล็อกอินอยู่ไหม? 
  // (สมมติว่าเก็บ token ไว้ใน localStorage)
  const isAuthenticated = localStorage.getItem('token'); 

  if (requiresAuth && !isAuthenticated) {
    // กรณี: หน้าต้องล็อกอิน + แต่ไม่มี token
    // ดีดกลับไปหน้า Login
    next('/Login');
  } else {
    // กรณี: หน้าไม่ต้องล็อกอิน หรือ มี token แล้ว
    // ปล่อยผ่านไปได้เลย
    next();
  }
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
axios.interceptors.response.use((response)=>{
  return response;
},
(error)=>{
  if (error.response)
  {
    if (error.response.status === 401 || error.response.status === 500)
    {
      const currentRoute = router.currentRoute.value;
        
        // ถ้าหน้านั้น requiresAuth = true ถึงจะดีดไป Login
        if (currentRoute.meta.requiresAuth) {
           handleLogOut();
        } else {
           // ถ้าอยู่หน้า Homepage (ไม่ต้อง Login) แต่ API error 401
           // แค่ลบ Token ทิ้งเงียบๆ ก็พอ ไม่ต้องเปลี่ยนหน้า
           localStorage.removeItem("token");
           // อาจจะเคลียร์ค่าใน Store ด้วย
           // taskStore.token = null; 
        }
    }
  }
})
for (const [key, component] of Object.entries(ElementPlusIconsVue)) {
  app.component(key, component);
}
app.mount("#app");
