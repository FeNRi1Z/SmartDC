<template>
  <div class="list-card">
    <h3 class="widget-title">{{ data.title }}</h3>
    <ul class="item-list">
      <li v-for="(item, index) in data.items" :key="index">{{ item }}</li>
    </ul>
  </div>
</template>

<script>
export default {
  name: 'ListCard',
  props: {
    data: {
      type: Object,
      required: true,
    },
  },
};
</script>

<style scoped>
.list-card {
  display: flex;
  flex-direction: column;
  padding: 1rem;
  height: 100%;
}
.widget-title {
  font-size: 1.2rem;
  font-weight: 600;
  margin: 0 0 1rem 0;
  color: black;
}
.item-list {
  list-style: none;
  padding: 0;
  margin: 0;
  overflow-y: auto;
}
.item-list li {
  padding: 0.5rem 0;
  border-bottom: 1px solid var(--quinary-color);
}
.item-list li:last-child {
  border-bottom: none;
}
</style>
