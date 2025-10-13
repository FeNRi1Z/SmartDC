<template>
	<header class="navbar">
		<div class="logo">
			<img
				src="../../assets/images/logo/SmartDC_logo.png"
				alt="SmartDC" />
			<h1>SmartDC</h1>
		</div>

		<nav
			v-if="!isMobile"
			class="menu">
			<RouterLink
				v-for="(item, i) in menus"
				:key="i"
				:to="item.route"
				class="nav-item">
				{{ item.label }}
			</RouterLink>
		</nav>

		<button
			class="icon-btn"
			v-if="isMobile"
			@click="toggleMenu">
			<el-icon><CaretBottom /></el-icon>
		</button>

		<div class="icons">
			<el-icon><BellFilled /></el-icon>
			<div class="avatar"></div>
		</div>

		<div
			v-if="isMobile && showMenu"
			class="dropdown-menu">
			<RouterLink
				v-for="(item, i) in menus"
				:key="i"
				:to="item.route"
				class="dropdown-item"
				@click="toggleMenu">
				{{ item.label }}
			</RouterLink>
		</div>

		<div
			v-if="isMobile && showMenu"
			class="menu-overlay"
			@click="toggleMenu"></div>
	</header>
</template>

<script>
export default {
	name: "Navbar",
	data() {
		return {
			showMenu: false,
			isMobile: false,
			menus: [
				{ label: "Dashboard", route: "/dashboard/overview" },
				{ label: "Sensors", route: "/sensors" },
				{ label: "Report", route: "/report" },
				{ label: "Users", route: "/users" },
				{ label: "Self-Service", route: "/self-service" },
			],
		};
	},
	methods: {
		toggleMenu() {
			this.showMenu = !this.showMenu;
		},
		handleResize() {
			this.isMobile = window.innerWidth <= 768;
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
.navbar {
	display: flex;
	align-items: center;
	justify-content: space-between;
	background-color: #2f4c72;
	padding: 0.5rem 1rem;
	color: white;
	position: relative;
	z-index: 200;
}

.logo {
	display: flex;
	align-items: center;
	gap: 0.5rem;
}

.logo img {
	height: 36px;
}

.menu {
	display: flex;
	gap: 1.2rem;
}

.nav-item {
	color: var(--septenary-color);
	text-decoration: none;
	font-weight: 500;
}

.nav-item:hover {
	color: var(--quinary-color);
}

.icon-btn {
	background: none;
	border: none;
	color: white;
	font-size: 1.6rem;
	cursor: pointer;
	z-index: 10;
	display: flex;
	align-items: center;
	justify-content: center;
}

/* ซ่อน nav ปกติเมื่อจอเล็กกว่า 770px */
@media (max-width: 768px) {
	.menu {
		display: none;
	}
}

.icons {
	display: flex;
	align-items: center;
	gap: 1rem;
}

.avatar {
	width: 32px;
	height: 32px;
	background-color: #cbd5e1;
	border-radius: 50%;
}

.dropdown-menu {
	position: absolute;
	top: 56px;
	left: 0;
	width: 100%;
	background-color: #2f4c72;
	display: flex;
	flex-direction: column;
	transform-origin: top;
	animation: slideDown 0.25s ease;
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
	color: white;
	padding: 0.75rem;
	border-top: 1px solid rgba(255, 255, 255, 0.1);
	text-align: center;
}

.menu-overlay {
  position: fixed;
  inset: 0;
background: rgba(0, 0, 0, 0.1);
  z-index: 250;
}
</style>
