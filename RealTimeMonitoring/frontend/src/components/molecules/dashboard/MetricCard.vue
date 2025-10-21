<template>
  <div class="metric-card">
    <span class="metric-title">{{ data.title }}</span>
    <div class="metric-body">
      <div class="metric-value">{{ data.value }}</div>
      <span v-if="data.icon" class="material-symbols-rounded card-icon">
        {{ data.icon }}
      </span>
    </div>
    <div class="metric-change" :class="getChangeClass(data.change)">
      {{ data.change }}
    </div>
  </div>
</template>

<script>
export default {
  name: "MetricCard",
  props: {
    data: {
      type: Object,
      required: true,
    },
  },
  methods: {
    getChangeClass(change) {
      if (!change) return "";
      return change.startsWith("+") ? "positive" : "negative";
    },
  },
};
</script>

<style scoped>
.metric-card {
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: 0.7rem;
  height: 100%;
}

.metric-title {
  font-size: 0.9rem;
  color: black;
}

.card-icon {
  font-size: 2rem;
  color: var(--primary-color);
  background-color: var(--septenary-color);
  padding: 0.5rem;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.material-symbols-rounded {
  font-variation-settings:
    "FILL" 1,
    "wght" 700,
    "GRAD" 0,
    "opsz" 24;
}

.metric-body {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
}

.metric-value {
  font-size: 2rem;
  font-weight: 700;
  color: var(--primary-color);
}

.metric-change {
  font-size: 0.8rem;
}

.metric-change.positive {
  color: green;
}

.metric-change.negative {
  color: red;
}
</style>
