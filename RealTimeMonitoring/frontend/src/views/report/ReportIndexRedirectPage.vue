<template>
  <div>Loading reports...</div>
</template>

<script>
import api from '../../api/axios';

export default {
  async mounted() {
    const res = await api.get('/api/reports');
    const list = await res.data;

    // ถ้าไม่มี report → redirect ไปสร้างใหม่
    if (list.length === 0) {
      return this.$router.push('/report/new');
    }

    // ไปตัวแรกสุด
    this.$router.push(`/report/${list[0].id}`);
  },
};
</script>
