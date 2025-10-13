<template>
	<div class="main-layout">
		<Navbar @toggleSidebar="toggleSidebar" />

		<div class="body-layout">
			<Sidebar
				v-if="!isMobile"
				:is-collapsed="isCollapsed"
				:menu-items="currentSidebarMenus"
				:sidebarHeader="currentSidebarHeader"
				@toggleSidebar="toggleSidebar" />
			<main
				class="main-content"
				:class="{ expanded: isCollapsed || isMobile }">
				<router-view />
			</main>
		</div>

		<!-- Mobile Bottom Menu -->
		<nav
			v-if="isMobile"
			class="bottom-nav">
			<div class="bottom-nav-scroll">
				<div
					v-for="(item, index) in currentSidebarMenus"
					:key="index"
					class="bottom-nav-item"
					:class="{ active: currentPath === item.route }"
					@click="goTo(item.route)">
					<el-icon
						v-if="item.icon"
						class="nav-icon">
						<component :is="item.icon" />
					</el-icon>
					<span>{{ item.label }}</span>
				</div>
			</div>
		</nav>
	</div>
</template>

<script>
import Navbar from "../components/organisms/Navbar.vue";
import Sidebar from "../components/organisms/Sidebar.vue";

export default {
	name: "MainLayout",
	components: { Navbar, Sidebar },
	data() {
		return {
			isCollapsed: false,
			isMobile: false,
			currentRoute: this.$route.name,
			sidebarHeader: {
				dashboard: { label: "Dashboard", icon: "Menu" },
			},
			sidebarMenus: {
				dashboard: [
					{ label: "Overview", icon: "Menu", route: "/dashboard/overview" },
					{ label: "Dashboard1", icon: "Menu", route: "/dashboard/1" },
					{ label: "Dashboard2", icon: "Menu", route: "/dashboard/2" },
					{ label: "Dashboard3", icon: "Menu", route: "/dashboard/3" },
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
	},
	methods: {
		toggleSidebar() {
			this.isCollapsed = !this.isCollapsed;
		},
		goTo(route) {
			this.$router.push(route);
		},
		handleResize() {
			this.isMobile = window.innerWidth <= 430;
		},
	},
	watch: {
		$route(to) {
			this.currentRoute = to.name;
		},
	},
	mounted() {
		this.handleResize();
		window.addEventListener("resize", this.handleResize);
	},
	beforeUnmount() {
		window.removeEventListener("resize", this.handleResize);
	},
};
</script>

<style scoped>
.main-layout {
	display: flex;
	flex-direction: column;
	height: 100vh;
	background-color: #e9eef3;
}

.body-layout {
	flex: 1;
	display: flex;
	overflow: hidden;
}

.main-content {
	flex: 1;
	transition: all 0.3s ease;
	padding: 1rem;
}

.main-content.expanded {
	margin-left: 0;
}

/* Bottom Nav (Mobile) */
.bottom-nav {
  background-color: #2f4c72;
  color: #fff;
  height: 56px;
  border-top: 1px solid rgba(255, 255, 255, 0.1);
  overflow-x: auto;
  scrollbar-width: none; /* Firefox */
  -ms-overflow-style: none; /* IE */
}

/* ซ่อน scrollbar ใน Chrome/Safari */
.bottom-nav::-webkit-scrollbar {
  display: none;
}

/* Container ของปุ่มทั้งหมด */
.bottom-nav-scroll {
  display: flex;
  flex-wrap: nowrap;
  width: 100%;
  overflow-x: auto;
  scroll-behavior: smooth;
  -webkit-overflow-scrolling: touch;
}

/* ปุ่มแต่ละอันใน bottom nav */
.bottom-nav-item {
  flex: 1 1 auto;              
  min-width: calc(100% / 4);
  text-align: center;
  padding: 0.3rem;
  font-size: 0.8rem;
  color: #cbd5e1;
  transition: all 0.25s ease;
  white-space: nowrap;
}

.bottom-nav-scroll:has(.bottom-nav-item:nth-child(5)) .bottom-nav-item {
  flex: 0 0 auto;
  width: auto;
  min-width: 70px;
}

/* Active */
.bottom-nav-item.active {
  background-color: #426b9a;
  color: #fff;
  font-weight: 600;
}

/* Icon */
.bottom-nav-item .nav-icon {
  display: block;
  font-size: 1.2rem;
  margin-bottom: 0.1rem;
}

@media (max-width: 430px) {
	.body-layout {
		flex-direction: column;
	}
}
</style>
