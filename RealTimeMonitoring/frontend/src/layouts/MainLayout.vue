<template>
  <div class="main-layout">
    <Navbar @toggle-sidebar="toggleSidebar" />

    <div class="body-layout">
      <Sidebar
        v-if="!isMobile"
        :is-collapsed="isCollapsed"
        :menu-items="currentSidebarMenus"
        :sidebar-header="currentSidebarHeader"
        @toggle-sidebar="toggleSidebar"
      />

      <main class="main-content" :class="{ expanded: isCollapsed || isMobile }">
        <div class="breadcrumb-wrapper">
          <el-breadcrumb separator=">">
            <el-breadcrumb-item
              v-for="(item, index) in breadcrumbItems"
              :key="index"
              :to="item.to"
              :class="{ active: index === breadcrumbItems.length - 1 }"
            >
              {{ item.label }}
            </el-breadcrumb-item>
          </el-breadcrumb>
        </div>
        <router-view />
      </main>
    </div>

    <nav v-if="isMobile" class="bottom-nav">
      <div class="bottom-nav-scroll">
        <BottomNavItem
          v-for="(item, index) in currentSidebarMenus"
          :key="index"
          :label="item.label"
          :icon="item.icon"
          :route="item.route"
          :is-active="$route.path === item.route"
        />
      </div>
    </nav>
  </div>
</template>

<script>
import Navbar from "../components/organisms/Navbar.vue";
import Sidebar from "../components/organisms/Sidebar.vue";
import BottomNavItem from "../components/molecules/BottomNavItem.vue";
import { ElBreadcrumb, ElBreadcrumbItem } from "element-plus";

export default {
  name: "MainLayout",
  components: {
    Navbar,
    Sidebar,
    BottomNavItem,
    ElBreadcrumb,
    ElBreadcrumbItem,
  },
  data() {
    return {
      isCollapsed: false,
      isMobile: false,
      currentRoute: this.$route.name,
      sidebarHeader: {
        dashboard: { label: "Dashboard", icon: "dashboard" },
        sensors: { label: "Sensors", icon: "sensors" },
        report: { label: "Report", icon: "docs" },
        users: { label: "Users", icon: "groups" },
        "self-service": {
          label: "Self-Service",
          icon: "deployed_code_account",
        },
        settings: { label: "Settings", icon: "manufacturing" },
      },
      sidebarMenus: {
        dashboard: [
          {
            label: "Overview",
            icon: "space_dashboard",
            route: "/dashboard/overview",
          },
          {
            label: "Dashboard1",
            icon: "space_dashboard",
            route: "/dashboard/1",
          },
          {
            label: "Dashboard2",
            icon: "space_dashboard",
            route: "/dashboard/2",
          },
          {
            label: "Dashboard3",
            icon: "space_dashboard",
            route: "/dashboard/3",
          },
        ],
        sensors: [
          { label: "Events", icon: "event_list", route: "/sensors/events" },
          { label: "Manage", icon: "build", route: "/sensors/manage" },
          { label: "Alert", icon: "e911_emergency", route: "/sensors/alert" },
        ],
        report: [{ label: "Report1", icon: "draft", route: "/report/1" }],
        users: [
          {
            label: "Register New User",
            icon: "person_add",
            route: "/users/register",
          },
          {
            label: "Edit User Information",
            icon: "person_edit",
            route: "/users/edit",
          },
        ],
        "self-service": [
          {
            label: "Events",
            icon: "event_list",
            route: "/self-service/events",
          },
          {
            label: "Manage Package",
            icon: "deployed_code",
            route: "/self-service/package",
          },
          { label: "Manage Rack", icon: "host", route: "/self-service/rack" },
        ],
        settings: [
          { label: "General", icon: "settings", route: "/settings/general" },
        ],
      },
    };
  },
  computed: {
    currentSidebarHeader() {
      const section = this.$route.path.split("/")[1];
      return this.sidebarHeader[section] || { label: "Null", icon: null };
    },
    currentSidebarMenus() {
      const section = this.$route.path.split("/")[1];
      return this.sidebarMenus[section] || [];
    },
    breadcrumbItems() {
      const parts = this.$route.path.split("/").filter(Boolean);
      const breadcrumbs = [];
      let path = "";

      for (let i = 0; i < parts.length; i++) {
        path += "/" + parts[i];
        let label = parts[i].replace(/-/g, " ");
        label = label.charAt(0).toUpperCase() + label.slice(1);
        breadcrumbs.push({
          label,
          to: i < parts.length - 1 ? path : null,
        });
      }
      return breadcrumbs;
    },
  },
  watch: {
    $route(to) {
      this.currentRoute = to.path;
    },
  },
  mounted() {
    this.handleResize();
    window.addEventListener("resize", this.handleResize);
    const savedState = localStorage.getItem("sidebar-collapsed");
    if (savedState !== null) {
      this.isCollapsed = savedState === "true";
    }
  },
  beforeUnmount() {
    window.removeEventListener("resize", this.handleResize);
  },
  methods: {
    toggleSidebar() {
      this.isCollapsed = !this.isCollapsed;
      localStorage.setItem("sidebar-collapsed", this.isCollapsed);
    },
    handleResize() {
      this.isMobile = window.innerWidth <= 768;
      if (this.isMobile) {
        this.isCollapsed = true;
      }
    },
  },
};
</script>

<style scoped>
.main-layout {
  display: flex;
  flex-direction: column;
  height: 100vh;
  background-color: var(--septenary-color);
}

.body-layout {
  flex: 1;
  display: flex;
  overflow: hidden;
}

.main-content {
  display: flex;
  flex-direction: column;
  flex: 1;
  overflow-y: auto;
  overflow-x: hidden;
  transition: all 0.3s ease;
  padding: 1rem;
  scroll-behavior: smooth;
}

.main-content.expanded {
  margin-left: 0;
}

.breadcrumb-wrapper {
  display: flex;
  align-items: center;
  padding: 0.5rem;
}
.el-breadcrumb {
  font-size: 0.85rem;
}
.el-breadcrumb__item.active .el-breadcrumb__inner {
  font-weight: 600;
  color: var(--primary-color);
}

.bottom-nav {
  background-color: var(--primary-color);
  color: var(--septenary-color);
  height: fit-content;
  overflow-x: auto;
  scrollbar-width: none;
  -ms-overflow-style: none;
}

.bottom-nav::-webkit-scrollbar {
  display: none;
}

.bottom-nav-scroll {
  display: flex;
  flex-wrap: nowrap;
  width: 100%;
  overflow-x: auto;
  scroll-behavior: smooth;
  -webkit-overflow-scrolling: touch;
}

@media (max-width: 430px) {
  .body-layout {
    flex-direction: column;
  }
}
</style>
