// src/stores/ui.js
import { defineStore } from "pinia";

export const useUIStore = defineStore("ui", {
  state: () => ({
    // --- Sidebar ---
    isCollapsed: false,

    // --- Responsive ---
    isMobile: window.innerWidth <= 768,

    // --- Navbar ---
    showMenu: false, // mobile dropdown menu
    activeDropdown: null, // bell / avatar

    // --- Auth modal (optional) ---
    isLoginModalVisible: false,

    // --- Breadcrumb (for reference if needed globally) ---
    breadcrumbItems: [],

    // --- Notifications (mock) ---
    notifications: [
      "Server Room A: Temperature Alert",
      "Rack 12: Power Fluctuation Detected",
      "Cooling System Maintenance Scheduled",
      "User Admin updated configuration",
      "Humidity normalized in Zone C",
    ],
  }),

  actions: {
    // Sidebar toggle + remember state
    toggleSidebar() {
      this.isCollapsed = !this.isCollapsed;
      localStorage.setItem("sidebar-collapsed", this.isCollapsed);
    },
    loadSidebarState() {
      const saved = localStorage.getItem("sidebar-collapsed");
      if (saved !== null) this.isCollapsed = saved === "true";
    },

    // Responsive handler
    handleResize() {
      this.isMobile = window.innerWidth <= 768;
      if (this.isMobile) this.isCollapsed = true;
      else this.loadSidebarState();
    },

    // Navbar actions
    toggleMenu() {
      this.showMenu = !this.showMenu;
    },
    closeMenu() {
      this.showMenu = false;
    },
    toggleDropdown(type, visible) {
      if (visible) {
        this.activeDropdown = type;
      } else if (this.activeDropdown === type) {
        this.activeDropdown = null;
      }
    },

    // Login modal
    toggleLoginModal() {
      this.isLoginModalVisible = !this.isLoginModalVisible;
    },
    closeLoginModal() {
      this.isLoginModalVisible = false;
    },
  },
});
