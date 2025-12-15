<template>
  <div>
    <div class="desktop-view">
      <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar-desktop"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-if="taskStore.isLoggedIn"
      >
        <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>
        <el-menu-item index="/Dashboard">Dashboard</el-menu-item>
        <el-sub-menu index="/Management">
          <template #title>Management</template>
          <el-menu-item index="/Management/Colocation"
            ><svg
              class="menu-icon"
              xmlns="http://www.w3.org/2000/svg"
              width="24"
              height="24"
              viewBox="0 0 24 24"
            >
              <path
                fill="currentColor"
                d="M2 4.6v4.8c0 .9.5 1.6 1.2 1.6h17.7c.6 0 1.2-.7 1.2-1.6V4.6C22 3.7 21.5 3 20.8 3H3.2C2.5 3 2 3.7 2 4.6M10 8V6H9v2zM5 8h2V6H5zm15 1H4V5h16zM2 14.6v4.8c0 .9.5 1.6 1.2 1.6h17.7c.6 0 1.2-.7 1.2-1.6v-4.8c0-.9-.5-1.6-1.2-1.6H3.2c-.7 0-1.2.7-1.2 1.6m8 3.4v-2H9v2zm-5 0h2v-2H5zm15 1H4v-4h16z"
              /></svg
            >Colocation</el-menu-item
          >
          <el-menu-item index="/Management/Bandwidth"
            ><svg
              class="menu-icon"
              xmlns="http://www.w3.org/2000/svg"
              width="24"
              height="24"
              viewBox="0 0 24 24"
            >
              <path
                fill="currentColor"
                d="M2 6a2 2 0 1 1 4 0v11a2 2 0 1 1-4 0zm16 0a2 2 0 1 1 4 0v11a2 2 0 1 1-4 0zm-1.5 0h-9v11h9z"
              />
            </svg>
            Bandwidth</el-menu-item
          >
        </el-sub-menu>
        <el-menu-item index="/Events">Events</el-menu-item>

        <el-sub-menu index="/Events">
          <template #title
            ><img
              class="notification"
              src="https://c.animaapp.com/zlQUN8r7/img/notifications.svg"
          /></template>
          <el-menu-item
            v-for="(item, index) in filteredEvents"
            :key="index"
            :class="[
              { Read: item.is_read === true },
              getStatusClass(item.status),
            ]"
            ><div
              @click.stop="handleMarkAsRead(item.id)"
              class="notification-item-content"
            >
              <span class="material-symbols-outlined unread-dot"> circle </span>
              Rack {{ item.rack_.rack_name }} :
              {{ item.to_package_.value }}
              {{ item.to_package_.service_type_.unit }} change -
              {{ item.status }}
            </div></el-menu-item
          >
        </el-sub-menu>
        <el-sub-menu index="5" popper-class="profile-popup-menu">
          <template #title
            ><span class="material-symbols-outlined profile-icon">
              account_circle
            </span></template
          >
          <el-menu-item index="/UserInformation"
            ><span class="material-symbols-outlined settings-icon">
              settings
            </span>
            Edit User Information</el-menu-item
          >
          <el-menu-item index="/ManageAlert"
            ><span class="material-symbols-outlined notification-icon">
              notifications
            </span>
            Manage Alert</el-menu-item
          >
          <el-menu-item index="/Login" @click="handleLogout"
            ><span class="material-symbols-outlined logout-icon"> logout </span>
            LogOut</el-menu-item
          >
        </el-sub-menu>
      </el-menu>

      <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar-desktop"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-else
      >
        <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>
        <el-button tag="router-link" to="/Login"> Login </el-button>
      </el-menu>
    </div>
    <!-- mobile view -->
    <div class="mobile-view">
      <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar-mobile"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-if="taskStore.isLoggedIn"
      >
        <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>

        <el-sub-menu index="/Events">
          <template #title
            ><img
              class="notification"
              src="https://c.animaapp.com/zlQUN8r7/img/notifications.svg"
          /></template>
          <el-menu-item
            v-for="(item, index) in filteredEvents"
            :key="index"
            :class="[
              { Read: item.is_read === true },
              getStatusClass(item.status),
            ]"
            ><div
              @click.stop="handleMarkAsRead(item.id)"
              class="notification-item-content"
            >
              <span class="material-symbols-outlined unread-dot"> circle </span>
              Rack {{ item.rack_.rack_name }} :
              {{ item.to_package_.value }}
              {{ item.to_package_.service_type_.unit }} change -
              {{ item.status }}
            </div></el-menu-item
          >
        </el-sub-menu>
        <el-sub-menu index="5">
          <template #title
            ><span class="material-symbols-outlined hamburger-icon">
              menu
            </span></template
          >
          <el-menu-item index="/Dashboard">Dashboard</el-menu-item>
          <el-sub-menu index="/Management">
            <template #title>Management</template>
            <el-menu-item index="/Management/Colocation"
              ><svg
                class="menu-icon"
                xmlns="http://www.w3.org/2000/svg"
                width="24"
                height="24"
                viewBox="0 0 24 24"
              >
                <path
                  fill="currentColor"
                  d="M2 4.6v4.8c0 .9.5 1.6 1.2 1.6h17.7c.6 0 1.2-.7 1.2-1.6V4.6C22 3.7 21.5 3 20.8 3H3.2C2.5 3 2 3.7 2 4.6M10 8V6H9v2zM5 8h2V6H5zm15 1H4V5h16zM2 14.6v4.8c0 .9.5 1.6 1.2 1.6h17.7c.6 0 1.2-.7 1.2-1.6v-4.8c0-.9-.5-1.6-1.2-1.6H3.2c-.7 0-1.2.7-1.2 1.6m8 3.4v-2H9v2zm-5 0h2v-2H5zm15 1H4v-4h16z"
                /></svg
              >Colocation</el-menu-item
            >
            <el-menu-item index="/Management/Bandwidth"
              ><svg
                class="menu-icon"
                xmlns="http://www.w3.org/2000/svg"
                width="24"
                height="24"
                viewBox="0 0 24 24"
              >
                <path
                  fill="currentColor"
                  d="M2 6a2 2 0 1 1 4 0v11a2 2 0 1 1-4 0zm16 0a2 2 0 1 1 4 0v11a2 2 0 1 1-4 0zm-1.5 0h-9v11h9z"
                />
              </svg>
              Bandwidth</el-menu-item
            >
          </el-sub-menu>
          <el-menu-item index="/Events">Events</el-menu-item>
          <el-menu-item index="/UserInformation"
            >Edit User Information</el-menu-item
          >
          <el-menu-item index="/ManageAlert">Manage Alert</el-menu-item>

          <el-menu-item index="/Login" @click="handleLogout"
            >Log Out</el-menu-item
          >
        </el-sub-menu>
      </el-menu>

      <el-menu
        :default-active="$route.path"
        mode="horizontal"
        @select="handleSelect"
        class="Navbar-mobile"
        background-color="var(--foundationprimarynormal)"
        text-color="var(--foundationseptenarynormal)"
        active-text-color="var(--foundation-quinarynormal)"
        :ellipsis="false"
        v-else
      >
        <el-menu-item index="/" class="home-menu-item">Home</el-menu-item>
        <el-button tag="router-link" to="/Login" class="login-button-mobile">
          Login
        </el-button>
      </el-menu>
    </div>
  </div>
</template>

<script>
import axios from "axios";
import { useRouter, useRoute } from "vue-router";
import { useTaskStore } from "../Stores/TaskStore.js";
export default {
  name: "Navbar",
  data() {
    return {
      tableEvent: [],
    };
  },
  setup() {
    const router = useRouter();
    const route = useRoute();
    const taskStore = useTaskStore();

    const handleSelect = (key) => {
      router.push(key);
    };
    return { route, handleSelect, taskStore };
  },
  computed: {
    filteredEvents() {
      return this.taskStore.allEvents.slice(0, 7);
    },
  },
  methods: {
    getStatusClass(status) {
      if (status === "Pending") {
        return "status-pending";
      } else if (status === "Canceled") {
        return "status-canceled";
      } else if (status === "In Progress") {
        return "status-in-progress";
      } else if (status === "Not Approved") {
        return "status-not-approved";
      } else if (status === "Success") {
        return "status-success";
      } else if (status === "Unsuccess") {
        return "status-unsuccess";
      }
    },
    handleLogout() {
      console.log("Logging out...");
      this.taskStore.clearToken();
      this.taskStore.disConnect();
      this.$router.push("/");
    },

    async handleMarkAsRead(eventId) {
      // 1. ยิง API บอกว่าอ่านแล้ว
      await this.taskStore.markAsRead(eventId);

      // 2. ***สำคัญมาก***: ต้องยัด ID ใส่ Store ไว้ เพื่อให้หน้า Events ปลายทางรู้ว่าจะต้องหาตัวไหน
      this.taskStore.selectEventRow = eventId;

      // 3. สั่งเปลี่ยนหน้า
      this.$router.push("/Events");
    },
  },
  created() {
    this.taskStore.fetchData("timestamp", "descending");
    if (!this.taskStore.connection) {
      this.taskStore.startConnect();
    }
  },
};
</script>

<style scoped>
.hamburger-icon,
.profile-icon {
  font-size: 32px;
  font-variation-settings: "FILL" 1, "wght" 400, "GRAD" 0, "opsz" 40;
}
.settings-icon,
.notification-icon {
  font-size: 30px;
  margin-right: 3%;
}
.logout-icon {
  font-size: 26px;
  margin-right: 5%;
}
.Navbar-desktop {
  display: flex !important;
  align-items: center;
  height: 110px;
}
.Navbar-mobile {
  display: none !important;
}
.el-menu-item,
:deep(.el-sub-menu__title),
.el-sub-menu > .el-menu-item {
  margin: 0;
  font-size: clamp(18px, 20px, 22px);
  font-family: "Inter", Helvetica;
  font-weight: 200;
}
.menu-icon {
  margin-right: 18px;
}
.el-button {
  background-color: var(--foundationseptenarynormal);
  color: var(--foundationsecondarynormal);
  font-size: 30px;
  margin-left: auto;
  margin-right: 10px;
  padding: 23px 30px;
  border-radius: 5px;
  text-decoration: none;
}
.el-button:hover {
  background-color: var(--foundationsecondarynormal);
  color: var(--foundationseptenarynormal);
  border-color: var(--foundationprimarynormal);
}
.home-menu-item {
  font-weight: bold;
  font-size: 30px;
  font-family: "Inter", Helvetica;
}

.notification,
.profile-menu {
  width: 30px;
  height: 30px;
}

.Navbar-desktop .el-sub-menu:nth-last-child(2) {
  margin-left: auto;
}

.el-menu-item:hover {
  background-color: var(--foundationprimarynormal) !important;
  color: var(--foundationseptenarynormal) !important;
}

.el-menu-item.is-active {
  background-color: var(--foundationprimarynormal) !important;
  color: var(--foundation-quinarynormal) !important;
}
.notification-item-content {
  display: flex;
  align-items: center; /* <-- นี่คือพระเอกที่จัดให้อยู่ตรงกลางแนวตั้งครับ */
}
@media screen and (max-width: 760px) {
  .hamburger-icon,
  .profile-icon {
    font-size: 24px;
    font-variation-settings: "FILL" 1, "wght" 400, "GRAD" 0, "opsz" 40;
  }
  li.el-sub-menu {
    width: 80px;
  }
  .Navbar-desktop {
    display: none !important;
  }
  .Navbar-mobile {
    display: flex !important;
    align-items: center;
    width: 100%;
  }
  .notification,
  .profile-menu {
    width: 20px;
    height: 20px;
  }
  .Navbar-mobile .el-sub-menu:nth-last-child(2) {
    margin-left: auto;
  }
  .login-button-mobile {
    border-radius: 10px;
    font-size: 24px;
    padding: 20px 25px;
  }
  .el-menu-item,
  :deep(.el-sub-menu__title),
  .el-sub-menu > .el-menu-item {
    font-size: clamp(16px, 18px, 20px);
  }
}
</style>

<style>
.el-menu--popup,
.el-menu--popup .el-menu-item,
.el-menu--popup .el-sub-menu__title {
  background-color: var(--foundationseptenarynormal) !important;
  color: var(--foundationprimarydarkhover) !important;
}
.el-menu--popup .el-menu-item.Read {
  color: var(--foundation-quinarynormal-active) !important;
}
.el-menu--popup .el-menu-item.Read .unread-dot {
  opacity: 0.4; /* เราจะทำให้ *จุด* จางลง (opacity 40%) 
                   แทนที่จะซ่อนไปเลย (opacity 0)
                   ผู้ใช้จะได้ยังพอมองเห็นสถานะเดิมของมันได้ครับ
                */
}
.el-menu--popup .el-menu-item .unread-dot {
  font-variation-settings: "FILL" 1; /* <-- เพิ่มบรรทัดนี้เข้าไปครับ */
  font-size: 14px;
  margin-right: 8px;
  opacity: 1;
  transition: all 0.3s ease; /* เพิ่ม transition ให้มันนุ่มนวล */
}
.el-menu--popup .el-menu-item.status-pending .unread-dot {
  color: #ffc425;
}
.el-menu--popup .el-menu-item.status-canceled .unread-dot {
  color: #a200ff;
}
.el-menu--popup .el-menu-item.status-in-progress .unread-dot {
  color: #00aedb;
}
.el-menu--popup .el-menu-item.status-not-approved .unread-dot {
  color: #f47835;
}
.el-menu--popup .el-menu-item.status-success .unread-dot {
  color: #8ec127;
}
.el-menu--popup .el-menu-item.status-unsuccess .unread-dot {
  color: #d41243;
}
</style>
