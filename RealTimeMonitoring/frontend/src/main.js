import { createApp } from 'vue';
import './assets/CSS/style.css'; //main css file
import App from './App.vue';

import router from './router';
import { createPinia } from 'pinia';

import { useAuthStore } from './store/auth';

import ElementPlus from 'element-plus';
import 'element-plus/dist/index.css';

const app = createApp(App);
const pinia = createPinia();
app.use(pinia);

const auth = useAuthStore(pinia);
auth.loadFromStorage();

app.use(router);
app.use(ElementPlus);

app.mount('#app');
