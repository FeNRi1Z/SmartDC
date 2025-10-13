<template>
	<aside :class="['sidebar', { collapsed: isCollapsed }]">
		<div class="sidebar-header">
            <el-icon><component :is="sidebarHeader.icon" /></el-icon>
			<h3 v-if="!isCollapsed">{{sidebarHeader.label}}</h3>
			<button @click="$emit('toggleSidebar')" class="icon-btn">
				<el-icon>
					<component :is="isCollapsed ? 'DArrowRight' : 'DArrowLeft'" />
				</el-icon>
			</button>
		</div>

		<ul class="sidebar-menu">
			<slot>
				<li
					v-for="(item, index) in menuItems"
					:key="index"
					class="menu-item"
					:class="{ active: currentRoute === item.route }"
					@click="goTo(item.route)">
					<el-icon><component :is="item.icon" /></el-icon>
					<span v-if="!isCollapsed">{{ item.label }}</span>
				</li>
			</slot>
		</ul>
	</aside>
</template>

<script>
export default {
	name: "Sidebar",
	props: {
		isCollapsed: Boolean,
        sidebarHeader: Object,
		menuItems: Array,
	},
	data() {
		return {
			currentRoute: this.$route.name,
		};
	},
	methods: {
		goTo(route) {
			this.$router.push(route);
		},
	},
	watch: {
		$route(to) {
			this.currentRoute = to.name;
		},
	},
};
</script>

<style scoped>
.sidebar {
	width: 220px;
	background-color: #cbd5e1;
	transition: all 0.3s ease;
	display: flex;
	flex-direction: column;
	overflow-y: auto;
}

.sidebar.collapsed {
	width: 70px;
}

.sidebar-header {
	display: flex;
	justify-content: space-between;
	align-items: center;
	padding: 0.8rem;
	font-weight: 600;
}

.icon-btn {
    background: none;
    border: none;
    cursor: pointer;
}

.sidebar-menu {
	list-style: none;
	padding: 0;
}

.menu-item {
	display: flex;
	align-items: center;
	gap: 0.8rem;
	padding: 0.7rem 1rem;
	cursor: pointer;
}

.menu-item.active {
	background-color: #e2e8f0;
	font-weight: 600;
}

.menu-item:hover {
	background-color: #d1d9e6;
}

.menu-item i {
	font-size: 1rem;
}
</style>
