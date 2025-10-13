import { createRouter, createWebHistory } from "vue-router";
import LoginPage from "../views/LoginPage.vue";
import MainLayout from "../layouts/MainLayout.vue";
import OverviewPage from "../views/dashboard/OverviewPage.vue";

const routes = [
	{
		path: "/",
		redirect: "/login",
	},
	{
		path: "/login",
		name: "login",
		component: LoginPage,
	},
	{
		path: "/dashboard",
		component: MainLayout,
		children: [
			{ path: "", redirect: "/dashboard/overview" },
			{ path: "overview", name: "overview", component: OverviewPage },
		],
	},
];

const router = createRouter({
	history: createWebHistory(import.meta.env.BASE_URL),
	routes,
});

export default router;
