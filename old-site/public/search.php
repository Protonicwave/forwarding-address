<?php
include '../inc/db.php';
$courses = rows('SELECT * FROM OldCourses WHERE Title = ?', [$_GET['q'] ?? '']);
$title = 'Untitled Document';
include '../inc/top.php';
?>
<p class="grey">Home &gt; Search &gt; Results</p>
<p><span class="h">Search Results</span></p>
<p>Your search returned <?= count($courses) ?> record(s).
<?php foreach ($courses as $course) { ?>
<br><a href="/course.php?id=<?= $course['Id'] ?>"><?= h($course['Title']) ?></a>
<?php } ?>
</p>
<p>Please ensure that you have entered the exact course title as it appears in the printed prospectus. Partial titles and abbreviations are not supported at this time.</p>
<p>For help with searching <a href="#">click here</a>. To report a problem with the search facility please telephone the Webmaster (mornings only).</p>
<p><a href="/">Back</a> | <a href="#">Top</a></p>
<p class="grey">Last modified: 11th January 2005, 11:20:37. <a href="#">Webmaster</a><br>Best viewed at 1024 x 768.</p>
<?php include '../inc/bottom.php';
