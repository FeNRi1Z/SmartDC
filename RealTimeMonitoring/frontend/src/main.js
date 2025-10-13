import { createApp } from 'vue'
import './assets/CSS/style.css' //main css file
import App from './App.vue'

import ElementPlus from 'element-plus'
import 'element-plus/dist/index.css'

import router from './router'

const app = createApp(App)

app.use(ElementPlus)
app.use(router)

app.mount("#app")