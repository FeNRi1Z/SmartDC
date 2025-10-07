<template>

        <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-if="isLoggedIn"
        >
            <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>
            <el-menu-item index="/Dashboard">Dashboard</el-menu-item>
            <el-sub-menu index="3">
                <template #title>Management</template>
                <el-menu-item index="/Management/Colocation">Colocation</el-menu-item>
                <el-menu-item index="/Management/Bandwidth">Bandwidth</el-menu-item>
            </el-sub-menu>
            <el-menu-item index="/Events">Events</el-menu-item>
            
            <el-sub-menu index="4">
                <template #title><img class= "notification" src="https://c.animaapp.com/zlQUN8r7/img/notifications.svg"></template>
                <el-menu-item index="/Events/1">Event 1 In Progress</el-menu-item>
                <el-menu-item index="/Events/2">Event 2 Success</el-menu-item>
                <el-menu-item index="/Events/3">Event 3 Pending</el-menu-item>
            </el-sub-menu>
            <el-sub-menu index="5">
                <template #title><img class="profile-menu"  src="https://c.animaapp.com/SWcYT8db/img/qlementine-icons-user-24.svg"></template>
                <el-menu-item index="/UserInformation">Edit User Information</el-menu-item>
                <el-menu-item index="/ManageAlert">Manage Alert</el-menu-item>
                <el-menu-item index="/Login">Log Out</el-menu-item>
            </el-sub-menu>
        </el-menu>

        <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-else
        >
            <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>
            <el-button 
            tag="router-link" 
            to="/Login"
            target="_blank"
            >
            Login
            </el-button>
        </el-menu>

</template>

<script >
import { useRouter, useRoute } from 'vue-router'
export default {
  name: 'Navbar',
  data(){
    return {
      isLoggedIn: true
    }
  },
  setup(){
    const router = useRouter()
    const route = useRoute()

    const handleSelect = (key) => {
    router.push(key)
    }
    return { route, handleSelect }
  }
}
</script>

<style scoped>
.Navbar { 
  display: flex !important;
  align-items: center;
  height: 110px;
}

.el-menu-item,
:deep(.el-sub-menu__title),
.el-sub-menu > .el-menu-item {
  margin: 0;
  font-size: 20px;
  font-family: "Inter", Helvetica;
  font-weight: 200;

}

.el-button {
  background-color: var(--foundationseptenarynormal);
  color: var(--foundationsecondarynormal);
  font-size: 30px;
  margin-left: auto;
  margin-right: 10px;
  padding: 23px 30px;
  border-radius: 10px;
  text-decoration: none;

}
.el-button:hover{
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
  border-color: var(--foundationprimarynormal);
}
.home-menu-item{
  font-weight: bold;
  font-size: 40px;
  font-family: "Inter", Helvetica;
}

.notification, .profile-menu {
  width: 30px; 
  height: 30px;
}

.Navbar .el-sub-menu:nth-last-child(2) {
  margin-left: auto;
}

/* เมนูหลัก และ Submenu title */
.el-menu--horizontal > .el-menu-item,
.el-menu--horizontal > .el-sub-menu__title {
  background-color: var(--foundationprimarynormal) !important;

}

/* ยกเลิก hover, active, focus เปลี่ยนสี */
.el-menu--horizontal > .el-menu-item:hover,
.el-menu--horizontal > .el-sub-menu__title:hover,
.el-menu--horizontal > .el-menu-item.is-active,
.el-menu--horizontal > .el-sub-menu.is-active .el-sub-menu__title,
.el-menu--horizontal > .el-menu-item:focus,
.el-menu--horizontal > .el-sub-menu__title:focus {
  background-color: var(--foundationprimarynormal) !important;

}

/* เมนูย่อยข้างใน */
.el-menu-item {
  background-color: var(--foundationprimarynormal) !important;

}

.el-menu-item:hover,
.el-menu-item.is-active,
.el-menu-item:focus {
  background-color: var(--foundationprimarynormal) !important;
}


</style>