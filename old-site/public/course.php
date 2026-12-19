<?php
include '../inc/db.php';
// .htaccess sends /courses/computer-science here as a slug. Older links give the number.
if (isset($_GET['slug'])) {
    $courses = rows('SELECT * FROM OldCourses WHERE Slug = ?', [$_GET['slug']]);
} else {
    $courses = rows('SELECT * FROM OldCourses WHERE Id = ?', [(int) ($_GET['id'] ?? 0)]);
}
if (!$courses) {
    include '../inc/notfound.php';
}
$course = $courses[0];
$dept = rows('SELECT * FROM OldDepartments WHERE Code = ?', [$course['DepartmentCode']])[0];
$name = h($course['Degree'] . ' ' . $course['Title']);
$length = [3 => 'three', 4 => 'four'][$course['LengthInYears']];
$including = $course['RequiredSubject'] ? ' including ' . h($course['RequiredSubject']) : '';
$title = 'Course Details';
include '../inc/top.php';
?>
<p class="grey">Home &gt; Depts &gt; <?= h($dept['Code']) ?> &gt; UG &gt; Course Details</p>
<p><span class="h"><?= $name ?></span> <span class="flash">NEW!</span></p>
<p>Welcome to the course page for <?= $name ?>. The programme is of <?= $length ?> years duration (full-time) and is delivered by the Department at the <?= h($dept['Site']) ?> site. Candidates will normally be expected to offer three subjects at A2<?= $including ?>, with grades in the region of <?= h($course['Grades']) ?>, although all applications are considered on their merits, and candidates offering other qualifications should contact the Admissions Secretary. For the structure of the programme <a href="#">click here</a>. For entry requirements <a href="#">click here</a>.</p>
<table class="grid"><tr><td><b>Yr</b></td><td><b>Core units</b></td></tr>
<?php for ($year = 1; $year <= $course['LengthInYears']; $year++) { ?>
<tr><td><?= $year ?></td><td><?= h($course["Year{$year}Units"]) ?></td></tr>
<?php } ?>
</table><br>
<p><a href="#">Printer friendly version</a> | <a href="/">Back</a> | <a href="#">Top</a></p>
<p class="grey">Last modified: <?= date('jS F Y, H:i:s', strtotime($course['LastModified'])) ?>. <a href="#"><?= h($dept['Code']) ?> Webmaster</a><br>This document has been approved by the head of department.<br>Best viewed at 1024 x 768.</p>
<?php include '../inc/bottom.php';
