import { defineStore } from 'pinia';

export const useUiStore = defineStore('ui', {
  state: () => ({
    isCollapsed: JSON.parse(localStorage.getItem('sidebar-collapsed')) || false,
    isMobile: false,
    showMobileMenu: false,
    sidebarHeader: {
      dashboard: { label: 'Dashboard', icon: 'dashboard' },
      sensors: { label: 'Sensors', icon: 'sensors' },
      report: { label: 'Report', icon: 'docs' },
      users: { label: 'Users', icon: 'groups' },
      'self-service': {
        label: 'Self-Service',
        icon: 'deployed_code_account',
      },
      settings: { label: 'Settings', icon: 'manufacturing' },
    },
    sidebarMenus: {
      dashboard: [
        {
          label: 'Overview',
          icon: 'space_dashboard',
          route: '/dashboard/overview',
        },
        {
          label: 'Dashboard1',
          icon: 'space_dashboard',
          route: '/dashboard/1',
        },
        {
          label: 'Dashboard2',
          icon: 'space_dashboard',
          route: '/dashboard/2',
        },
        {
          label: 'Dashboard3',
          icon: 'space_dashboard',
          route: '/dashboard/3',
        },
      ],
      sensors: [
        { label: 'Events', icon: 'event_list', route: '/sensors/events' },
        { label: 'Manage', icon: 'build', route: '/sensors/manage' },
        { label: 'Alert', icon: 'e911_emergency', route: '/sensors/alert' },
      ],
      report: [{ label: 'Report1', icon: 'draft', route: '/report/1' }],
      users: [
        {
          label: 'Register New User',
          icon: 'person_add',
          route: '/users/register',
        },
        {
          label: 'Edit User Information',
          icon: 'person_edit',
          route: '/users/edit',
        },
      ],
      'self-service': [
        {
          label: 'Events',
          icon: 'event_list',
          route: '/self-service/events',
        },
        {
          label: 'Manage Package',
          icon: 'deployed_code',
          route: '/self-service/package',
        },
        { label: 'Manage Rack', icon: 'host', route: '/self-service/rack' },
      ],
      settings: [
        { label: 'General', icon: 'settings', route: '/settings/general' },
      ],
    },
  }),
  actions: {
    handleResize() {
      this.isMobile = window.innerWidth <= 768;
      if (this.isMobile && !this.isCollapsed) {
        this.isCollapsed = true;
        localStorage.setItem('sidebar-collapsed', true);
      }
    },
    toggleMobileMenu() {
      this.showMobileMenu = !this.showMobileMenu;
    },
    toggleSidebar() {
      this.isCollapsed = !this.isCollapsed;
      localStorage.setItem('sidebar-collapsed', this.isCollapsed);
    },
  },
  getters: {
    /**
     * @param {object} state
     * @returns {function(string): object}
     */
    currentSidebarHeader: (state) => {
      return (routePath) => {
        const section = routePath.split('/')[1];
        return state.sidebarHeader[section] || { label: 'Error', icon: '' };
      };
    },

    /**
     * @param {object} state
     * @returns {function(string): array}
     */
    currentSidebarMenus: (state) => {
      return (routePath) => {
        const section = routePath.split('/')[1];
        return state.sidebarMenus[section] || [];
      };
    },
  },
});
