<?php
include '../inc/db.php';
$depts = rows('SELECT * FROM OldDepartments WHERE Code = ?', [$_GET['code'] ?? '']);
if (!$depts) {
    include '../inc/notfound.php';
}
$dept = $depts[0];
$courses = rows('SELECT * FROM OldCourses WHERE DepartmentCode = ? ORDER BY Id', [$dept['Code']]);
$title = 'Untitled Document';
include '../inc/top.php';
?>
<p class="grey">Home &gt; Depts &gt; <?= h($dept['Code']) ?> &gt; UG</p>
<p><span class="h">Undergraduate Courses</span></p>
<p>The following courses are offered by the Department. For full details of a course select the title.</p>
<?php foreach ($courses as $course) { ?>
<p>&raquo; <a href="/course.php?id=<?= $course['Id'] ?>"><?= h($course['Degree'] . ' ' . $course['Title']) ?></a></p>
<?php } ?>
<p><a href="/">Back</a> | <a href="#">Top</a></p>
<p class="grey">Last modified: 21st September 2006, 08:57:30. <a href="#"><?= h($dept['Code']) ?> Webmaster</a><br>Best viewed at 1024 x 768.</p>
<?php include '../inc/bottom.php';
