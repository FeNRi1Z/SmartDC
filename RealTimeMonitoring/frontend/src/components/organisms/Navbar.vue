<template>
  <div>
    <header class="navbar" :class="{ showMobileMenu: showMobileMenu }">
      <NavbarLogo />

      <!-- Desktop Menu -->
      <nav v-if="!isMobile" class="menu">
        <RouterLink
          v-for="(item, i) in menus"
          :key="i"
          :to="item.route"
          class="nav-item"
          :class="{
            active: $route.path.split('/')[1] === item.route.split('/')[1],
          }"
        >
          {{ item.label }}
        </RouterLink>
      </nav>

      <!-- Mobile Menu -->
      <button v-if="isMobile" class="menu-toggle-btn" @click="toggleMobileMenu">
        <transition name="rotate-fade" mode="out-in">
          <span
            :key="showMobileMenu"
            class="material-symbols-rounded"
            :style="{
              fontVariationSettings:
                '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
              color: 'var(--septenary-color)',
            }"
          >
            {{ showMobileMenu ? 'close' : 'dehaze' }}
          </span>
        </transition>
      </button>

      <div v-if="isMobile && showMobileMenu" class="dropdown-menu">
        <RouterLink
          v-for="(item, i) in menus"
          :key="i"
          :to="item.route"
          class="dropdown-item"
          :class="{
            active: $route.path.split('/')[1] === item.route.split('/')[1],
          }"
          @click="toggleMobileMenu"
        >
          {{ item.label }}
        </RouterLink>
      </div>

      <div
        v-if="isMobile && showMobileMenu"
        class="menu-overlay"
        @click="toggleMobileMenu"
      />

      <!-- Right -->
      <div class="icons">
        <!-- Notifications -->
        <el-dropdown
          placement="bottom-end"
          trigger="click"
          @visible-change="onDropdownVisibleChange('bell', $event)"
        >
          <el-badge
            :hidden="!hasNewNotification"
            is-dot
            :offset="[-4, 5]"
            @click.stop
          >
            <span
              class="material-symbols-rounded"
              :style="{
                fontVariationSettings:
                  '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
                color: 'var(--septenary-color)',
                cursor: 'pointer',
              }"
            >
              notifications
            </span>
          </el-badge>
          <template #dropdown>
            <div class="notif-dropdown">
              <p class="notif-header">Recent Events</p>
              <ul class="notif-list">
                <li
                  v-for="(noti, i) in notifications"
                  :key="i"
                  class="notif-item"
                >
                  <span
                    class="material-symbols-rounded"
                    :style="{
                      fontVariationSettings:
                        '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
                      color: 'var(--primary-color)',
                    }"
                  >
                    notifications
                  </span>
                  <span>
                    {{ noti.sensorName }} - {{ noti.eventType }} @
                    {{ formatDateTime(noti.timestamp) }}
                  </span>
                </li>
              </ul>
              <div v-if="!notifications.length" class="notif-empty">
                <span class="material-symbols-rounded empty-icon"
                  >notifications_off</span
                >
                <p>No new events</p>
              </div>
            </div>
          </template>
        </el-dropdown>

        <!-- User Menu -->
        <el-dropdown
          ref="avatarDropdown"
          placement="bottom-end"
          trigger="click"
          @visible-change="onDropdownVisibleChange('avatar', $event)"
        >
          <el-avatar
            :src="
              profileSrc ||
              'https://cube.elemecdn.com/3/7c/3ea6beec64369c2642b92c6726f1epng.png'
            "
            class="avatar"
            @click.stop
          />

          <template #dropdown>
            <div class="dropdown-links">
              <div
                class="dropdown-link"
                @click="onDropdownProfileSelected('settings')"
              >
                <span
                  class="material-symbols-rounded"
                  :style="{
                    fontVariationSettings:
                      '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
                    'font-size': '20px',
                  }"
                >
                  manufacturing
                </span>
                <span>Settings</span>
              </div>
              <div
                class="dropdown-link"
                @click="onDropdownProfileSelected('logout')"
              >
                <span
                  class="material-symbols-rounded"
                  :style="{
                    fontVariationSettings:
                      '\'FILL\' 1, \'wght\' 700, \'GRAD\' 0, \'opsz\' 24',
                    'font-size': '20px',
                  }"
                >
                  logout
                </span>
                <span>Logout</span>
              </div>
            </div>
          </template>
        </el-dropdown>
      </div>
    </header>

    <BaseModal
      :visible="logoutConfirmModal"
      title="Confirm Logout"
      :width="`400px`"
      :is-center="true"
      :close-on-click-modal="true"
      :close-on-press-e-s-c="true"
      @update:visible="logoutConfirmModal = $event"
      @confirm="confirmLogout"
      @cancel="cancelLogout"
    >
      <div class="logout-modal-body">
        <p>Are you sure you want to log out?</p>
      </div>

      <template #footer="{ confirm, cancel }">
        <el-button text :disabled="loading" :loading="loading" @click="cancel">
          Cancel
        </el-button>
        <el-button
          color="var(--primary-color)"
          :disabled="loading"
          :loading="loading"
          @click="confirm"
        >
          Logout
        </el-button>
      </template>
    </BaseModal>
  </div>
</template>

<script>
import { formatDateTime } from '../../utils/dateFormat';
import NavbarLogo from '../atoms/NavbarLogo.vue';
import BaseModal from '../molecules/BaseModal.vue';

import { ElDropdown, ElBadge } from 'element-plus';

import { startConnection, getSensorConnection } from '../../services/signalr';

import { useUiStore } from '../../store/ui';
import { useAuthStore } from '../../store/auth';
import { useSensorStore } from '../../store/sensor';
import { mapWritableState } from 'pinia';
import { mapActions } from 'pinia';
import { mapState } from 'pinia';

export default {
  name: 'Navbar',
  components: { NavbarLogo, BaseModal, ElDropdown, ElBadge },
  data() {
    return {
      logoutConfirmModal: false,
      profileSrc: null,
      activeDropdown: null,
      hasNewNotification: false,
      menus: [
        { label: 'Dashboard', route: '/dashboard' },
        { label: 'Sensors', route: '/sensors' },
        { label: 'Report', route: '/report' },
        { label: 'Users', route: '/users' },
        { label: 'Self-Service', route: '/self-service' },
      ],
    };
  },
  computed: {
    ...mapWritableState(useUiStore, ['isMobile', 'showMobileMenu']),
    ...mapWritableState(useAuthStore, ['loading', 'error']),
    ...mapState(useSensorStore, ['notifications']),
  },
  watch: {
    notifications: {
      handler(newVal) {
        if (newVal.length > 0) {
          this.hasNewNotification = true;
        }
      },
      deep: true,
    },
  },
  async mounted() {
    this.handleResize();
    window.addEventListener('resize', this.handleResize);

    const conn = getSensorConnection();

    conn.off('noti-created');
    // New event notification
    conn.on('noti-created', (dto) => {
      this.addRealtimeNoti(dto);
    });

    await startConnection();
  },
  beforeUnmount() {
    window.removeEventListener('resize', this.handleResize);

    const conn = getSensorConnection();
    conn.off('noti-created');
  },
  methods: {
    ...mapActions(useUiStore, ['toggleMobileMenu', 'handleResize']),
    ...mapActions(useSensorStore, ['addRealtimeNoti']),
    formatDateTime,
    onDropdownVisibleChange(type, visible) {
      if (type === 'bell' && visible) {
        this.hasNewNotification = false; // <-- reset badge
      }
      if (visible) {
        if (this.activeDropdown && this.activeDropdown !== type) {
          const dropdowns = document.querySelectorAll('.el-dropdown');
          dropdowns.forEach((el) => {
            const inst = el.__vueParentComponent?.proxy;
            if (inst && inst.handleClickOutside) inst.handleClickOutside();
          });
        }
        this.activeDropdown = type;
      } else if (this.activeDropdown === type) {
        this.activeDropdown = null;
      }
    },
    async onDropdownProfileSelected(action) {
      if (action === 'settings') {
        this.showMobileMenu = false;
        this.$refs.avatarDropdown.handleClose();
        this.$router.push('/settings');
      } else if (action === 'logout') {
        this.logoutConfirmModal = true;
      }
    },
    cancelLogout() {
      this.logoutConfirmModal = false;
    },
    async confirmLogout() {
      const authStore = useAuthStore();
      const result = await authStore.logout();
      if (result) {
        this.logoutConfirmModal = false;
        this.$router.push('/login');
      }
    },
  },
};
</script>

<style scoped>
.navbar {
  height: 70px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  background-color: var(--primary-color);
  box-shadow: 0 5px 5px -5px rgba(0, 0, 0, 0.4);
  padding: 0 0.5rem;
  color: var(--septenary-color);
  position: relative;
  z-index: 200;
}

.navbar.showMobileMenu {
  box-shadow: 0 2.5px 2.5px 2.5px rgba(0, 0, 0, 0.9);
}

.menu {
  display: flex;
  gap: 1.2rem;
}

@media (max-width: 768px) {
  .menu {
    display: none;
  }
}

.nav-item {
  color: var(--septenary-color);
  text-decoration: none;
  font-weight: 500;
}

.nav-item:hover {
  color: var(--quinary-color);
}

.nav-item.active {
  color: var(--quinary-color);
  font-weight: 600;
}

.icons {
  display: flex;
  align-items: center;
  gap: 1rem;
  z-index: 300;
}

.menu-toggle-btn {
  background: none;
  border: none;
  cursor: pointer;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0.3rem;
  transition: transform 0.15s ease;
}

.menu-toggle-btn:active {
  transform: scale(0.5);
}

.rotate-fade-enter-active,
.rotate-fade-leave-active {
  transition: all 0.15s ease;
}

.rotate-fade-enter-from {
  opacity: 0;
  transform: rotate(-90deg) scale(0.8);
}

.rotate-fade-enter-to {
  opacity: 1;
  transform: rotate(0deg) scale(1);
}

.rotate-fade-leave-from {
  opacity: 1;
  transform: rotate(0deg) scale(1);
}

.rotate-fade-leave-to {
  opacity: 0;
  transform: rotate(90deg) scale(0.8);
}

.dropdown-menu {
  position: absolute;
  top: 70px;
  left: 0;
  width: 100%;
  backdrop-filter: blur(5px);
  background-color: color-mix(in srgb, var(--primary-color) 40%, transparent);
  box-shadow: 0 5px 5px 0 rgba(0, 0, 0, 0.1);
  display: flex;
  flex-direction: column;
  transform-origin: top;
  animation: slideDown 0.3s ease;
  z-index: 300;
}

@keyframes slideDown {
  from {
    transform: scaleY(0);
    opacity: 0;
  }
  to {
    transform: scaleY(1);
    opacity: 1;
  }
}

.dropdown-item {
  color: var(--septenary-color);
  font-weight: 500;
  padding: 0.75rem;
  text-align: center;
  text-decoration: none;
}

.dropdown-item:hover {
  color: var(--quinary-color);
  background-color: color-mix(in srgb, var(--primary-color) 50%, transparent);
}

.dropdown-item.active {
  color: var(--quinary-color);
  font-weight: 600;
}

.menu-overlay {
  position: fixed;
  inset: 0;
  z-index: 250;
  top: 70px;
  background: rgba(0, 0, 0, 0.2);
}

.notif-dropdown {
  background: var(--septenary-color);
  border-radius: 5px;
  min-width: 220px;
  padding: 0.5rem 0;
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.2);
}

.notif-header {
  color: var(--primary-color);
  font-size: 1rem;
  font-weight: 700;
  padding: 0.2rem 0.7rem 0.7rem;
  border-bottom: 1px solid rgba(0, 0, 0, 0.05);
}

.notif-list {
  list-style: none;
  margin: 0;
  padding: 0.25rem 0;
}

.notif-item {
  display: flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.4rem 1rem;
  font-size: 0.9rem;
  cursor: default;
}

.notif-item:hover {
  background-color: rgba(0, 0, 0, 0.05);
}

.notif-empty {
  padding: 20px;
  text-align: center;
  color: #7a869a;
}

.item {
  margin-top: 10px;
  margin-left: 40px;
}

.empty-icon {
  font-size: 36px;
  opacity: 0.6;
  display: block;
  margin-bottom: 6px;
}

.empty {
  text-align: center;
  color: #888;
  font-size: 0.9rem;
  padding: 0.5rem 0;
}

.avatar {
  width: clamp(40px, 4vw, 50px);
  height: clamp(40px, 4vw, 50px);
  background-color: var(--septenary-color);
  cursor: pointer;
}

.dropdown-links {
  background-color: var(--septenary-color);
  display: flex;
  flex-direction: column;
  padding: 0.25rem 0;
}

.dropdown-link {
  font-size: 16px;
  font-weight: 500;
  display: flex;
  align-items: center;
  gap: 1rem;
  padding: 0.5rem 1.5rem;
  cursor: pointer;
  transition: background 0.3s ease;
}

.dropdown-link .el-icon {
  font-size: 20px;
  color: black;
}

.dropdown-link:hover,
.dropdown-link:hover .el-icon,
.dropdown-link:hover span {
  color: var(--primary-color);
}

.logout-modal-body {
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 15px;
  color: #303133;
}
</style>
