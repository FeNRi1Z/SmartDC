<template>
  <div class="contain-wrapper">
    <div class="header">
      <h2>Sensors Events</h2>
      <div>
        <el-button
          v-if="true"
          text
          type="info"
          style="text-decoration: underline"
          >Reset</el-button
        >
        <el-button
          class="filter-btn"
          color="var(--primary-color)"
          @click="handleFilter"
        >
          <div class="filter-btn-content">
            <span class="material-symbols-rounded">filter_alt</span>
            <span v-if="true">Filter</span>
          </div>
        </el-button>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: "SensorEventsPage",
  data() {
    return {
      isFilter: false,
    };
  },
};
</script>

<style>
.contain-wrapper {
  display: flex;
  flex-direction: column;
  justify-content: center;
}

.header {
  display: flex;
  flex-direction: row;
  align-items: center;
  justify-content: space-between;
  padding: 0.5rem;
}

.header h2 {
  color: var(--primary-color);
  font-size: clamp(1.2rem, 2vw, 1.5rem);
}

.filter-btn {
  border-radius: 5px !important;
  padding: clamp(0.8rem, 2vw, 1.3rem) clamp(0.6rem, 2vw, 0.7rem) !important;
}

.filter-btn-content {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: clamp(0.1rem, 2vw, 0.5rem);
}

.filter-btn .material-symbols-rounded {
  font-variation-settings:
    "FILL" 0,
    "wght" 700,
    "GRAD" 0,
    "opsz" 24;
  font-size: clamp(1.5rem, 2vw, 1.7rem);
  color: var(--septenary-color);
}

.filter-btn span {
  font-size: clamp(1rem, 1vw, 1.1rem);
  font-weight: 600;
}
</style>
