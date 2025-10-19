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
				<BottomNavItem
					v-for="(item, index) in currentSidebarMenus"
					:key="index"
					:label="item.label"
					:icon="item.icon"
					:route="item.route"
					:isActive="$route.path === item.route" />
			</div>
		</nav>
	</div>
</template>

<script>
	import Navbar from "../components/organisms/Navbar.vue";
	import Sidebar from "../components/organisms/Sidebar.vue";
	import BottomNavItem from "../components/molecules/BottomNavItem.vue";

	export default {
		name: "MainLayout",
		components: { Navbar, Sidebar, BottomNavItem },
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
					"self-service": { label: "Self-Service", icon: "deployed_code_account" },
					settings: { label: "Settings", icon: "manufacturing" },
				},
				sidebarMenus: {
					dashboard: [
						{ label: "Overview", icon: "space_dashboard", route: "/dashboard/overview" },
						{ label: "Dashboard1", icon: "space_dashboard", route: "/dashboard/1" },
						{ label: "Dashboard2", icon: "space_dashboard", route: "/dashboard/2" },
						{ label: "Dashboard3", icon: "space_dashboard", route: "/dashboard/3" },
					],
					sensors: [
						{ label: "Events", icon: "event_list", route: "/sensors/events" },
						{ label: "Manage", icon: "build", route: "/sensors/manage" },
						{ label: "Alert", icon: "e911_emergency", route: "/sensors/alert" },
					],
					report: [{ label: "Report1", icon: "draft", route: "/report/1" }],
					users: [
						{ label: "Register New User", icon: "person_add", route: "/users/register" },
						{ label: "Edit User Information", icon: "person_edit", route: "/users/edit" },
					],
					"self-service": [
						{ label: "Events", icon: "event_list", route: "/self-service/events" },
						{ label: "Manage Package", icon: "deployed_code", route: "/self-service/package" },
						{ label: "Manage Rack", icon: "host", route: "/self-service/rack" },
					],
					settings: [{ label: "General", icon: "settings", route: "/settings/general" }],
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
				this.isMobile = window.innerWidth <= 768;
				if (this.isMobile) {
					this.isCollapsed = true;
				}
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

	.bottom-nav {
		background-color: var(--primary-color);
		color: var(--septenary-color);
		height: 64px;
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
