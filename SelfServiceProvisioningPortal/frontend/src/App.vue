<template>
  <div class="MainApp">
    <Navbar v-if="$route.path !== '/Login'" ></Navbar>
    <router-view ></router-view>
  </div>
</template>

<script>

import { h } from 'vue';
import Navbar from './components/Navbar.vue'
export default {
  name: 'App',
  data(){
    return {
      result_login: ''
    }
  },
  components:{
    Navbar,
  },

}
</script>

<style scoped>
.MainApp{
  background-color: var(--foundationseptenarynormal);
  min-height: 100vh;
}
</style>