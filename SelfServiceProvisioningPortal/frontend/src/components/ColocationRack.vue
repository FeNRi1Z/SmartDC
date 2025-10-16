<template>
  <div>
    <h1 class="title">Colocation Management</h1>
    <p class="detail-colocation">
      Select rack and click next to edit your package
    </p>
    <el-table
      :data="tableRack.data"
      border
      style="width: clamp(65%, 70%, 950px);"
      :cellStyle="cellStyle"
      :header-cell-style="{
        backgroundColor: 'var(--foundationprimarynormal)',
        color: 'var(--foundation-septenarylight-hover)',
        fontWeight: 'bold',
        textAlign: 'left',
        fontSize: '24px',
        height: '80px',
      }"
      :row-style="{ height: '60px' }"
      highlight-current-row
      @current-change="handleCurrentChange"
      :row-class-name="tableRowClassName"
    >
      <el-table-column prop="name" label="Rack" />
      <el-table-column prop="location" label="Location"  />
      <el-table-column prop="current" label="Current Package" />
      <el-table-column prop="status" label="Status" />
    </el-table>

    <div class="mobile-view">
      <el-card
        v-for="(item, index) in tableRack.data"
        :key="index"
        class="card-mobile"
        @click="handleCurrentChange(item)"
        :class ="{'custom-current-row': item === currentRow}"
      >
        <h2 class="name-package">{{ item.name }}</h2>
        <p class="location-package">{{ item.location }}</p>
      </el-card>
    </div>
    <div class="button-next">
    <el-button class="next-page" type="primary" @click="goToNextPage"
      >Next</el-button
    >
    </div>
  </div>
</template>

<script>
import axios from "axios";
export default {
  name: "ColocationRack",
  data() {
    return {
      currentRow: null,
      tableRack: [],
    };
  },
  methods: {
    handleCurrentChange(val) {
      this.currentRow = val;
    },
    tableRowClassName({ row }) {
      return row === this.currentRow ? "custom-current-row" : "";
    },
    goToNextPage() {
      this.$router.push({
        name: "ColocationPackage", // ใช้ชื่อ route
        params: { id: this.currentRow.name }, // ต้องตรงกับ :id ใน path
      });
    },
  },
  beforeMount() {
    axios.get("http://localhost:5181/api/Rack/GetAllRacks").then((response) => {
      this.tableRack = response.data;
      console.log(this.tableRack);
    });
  },
};
</script>

<style scoped>
.el-table {
  margin-top: 2%;
  margin-left: auto;
  margin-right: auto;
  font-size: 20px;
  color: var(--foundationprimarydark-hover);
  font-family: "Inter", Helvetica;
}
.el-card {
  display: none;
}
:deep(.el-table--border) {
  border: 1px solid var(--foundation-accentnormal);
}
:deep(.el-table--border th.el-table__cell),
:deep(.el-table--border td.el-table__cell) {
  border-right: 1px solid var(--foundation-accentnormal);
  border-bottom: 1px solid var(--foundation-accentnormal);
}
h1 {
  width: clamp(65%, 70%, 950px);
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  color: var(--foundationprimarynormal);
  font-size: 40px;
  font-family: "Inter", Helvetica;
  font-weight: bold;
}
.detail-colocation {
 width: clamp(65%, 70%, 950px);
  margin-left: auto;
  margin-right: auto;
  color: var(--foundationprimarydark-hover);
  font-size: 20px;
  font-family: "Inter", Helvetica;
}
.button-next{
  width: clamp(65%, 70%, 950px);
  margin-left: auto;
  margin-right: auto;
  margin-top: 3%;
  display: flex;
  justify-content: flex-end;
}
.next-page {
  font-size: clamp(16px,18px, 24px);
  height: 40px;
  background-color: var(--foundationsecondarynormal);
  color: var(--foundation-septenarylight-hover);
  width: clamp(15%, 20%, 70px);
  margin-top: 3%;
}
.next-page:hover {
  background-color: var(--foundationprimarynormal);
  color: var(--foundation-septenarylight-hover);
}
.el-table .custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;

}

@media screen and (max-width: 760px) {
  .el-table {
    display: none;
  }
  .mobile-view {
    width: clamp(65%, 70%, 950px);
    display: flex;
    flex-wrap: wrap;
    gap: 10px;
    margin-left: auto;
    margin-right: auto;
  }
  .el-card {
    display: block;
    width: 150px;
    font-size: 16px;
  }
  .el-card.custom-current-row {
  background-color: var(--foundation-quinarynormal) !important;

}
  p {
    font-size: 16px;
    margin-left: auto;
    margin-right: auto;
  }
  h1 {
    font-size: 40px;
  }
  .detail-colocation,
  h1,
  .mobile-view {
    width: 90%;
  }
  .next-page {
    font-size: 20px;
    width: 10%;
    margin-left: 73%;
  }
}
</style>
