ı~
ZD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\Services\TaskService.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
Services% -
;- .
public 
class 
TaskService 
: 
ITaskService '
{ 
private 
readonly 
IUnitOfWork  
_unitOfWork! ,
;, -
private 
readonly 
IMapper 
_mapper $
;$ %
private 
readonly 
ITaskValidator #

_validator$ .
;. /
public 

TaskService 
( 
IUnitOfWork "

unitOfWork# -
,- .
IMapper/ 6
mapper7 =
,= >
ITaskValidator? M
	validatorN W
)W X
{ 
_unitOfWork 
= 

unitOfWork  
??! #
throw$ )
new* -!
ArgumentNullException. C
(C D
nameofD J
(J K

unitOfWorkK U
)U V
)V W
;W X
_mapper 
= 
mapper 
?? 
throw !
new" %!
ArgumentNullException& ;
(; <
nameof< B
(B C
mapperC I
)I J
)J K
;K L

_validator 
= 
	validator 
?? !
throw" '
new( +!
ArgumentNullException, A
(A B
nameofB H
(H I
	validatorI R
)R S
)S T
;T U
} 
public   

async   
Task   
<   
TaskDto   
?   
>   
GetTaskAsync    ,
(  , -
int  - 0
id  1 3
)  3 4
{!! 
var"" 
task"" 
="" 
await"" 
_unitOfWork"" $
.""$ %
Tasks""% *
.""* +
GetByIdAsync""+ 7
(""7 8
id""8 :
)"": ;
??## 
throw## 
new## 
NotFoundException## *
(##* +
$str##+ 1
,##1 2
id##3 5
)##5 6
;##6 7
return%% 
_mapper%% 
.%% 
Map%% 
<%% 
TaskDto%% "
>%%" #
(%%# $
task%%$ (
)%%( )
;%%) *
}&& 
public(( 

async(( 
Task(( 
<(( 
PagedResult(( !
<((! "
TaskDto((" )
>(() *
>((* +"
GetTasksByProjectAsync((, B
(((B C
int((C F
	projectId((G P
,((P Q
int((R U

pageNumber((V `
=((a b
$num((c d
,((d e
int((f i
pageSize((j r
=((s t
$num((u w
)((w x
{)) 
var** 
tasks** 
=** 
await** 
_unitOfWork** %
.**% &
Tasks**& +
.**+ ,"
GetByProjectPagedAsync**, B
(**B C
	projectId**C L
,**L M

pageNumber**N X
,**X Y
pageSize**Z b
)**b c
;**c d
var++ 
allTasks++ 
=++ 
await++ 
_unitOfWork++ (
.++( )
Tasks++) .
.++. /
GetByProjectIdAsync++/ B
(++B C
	projectId++C L
)++L M
;++M N
return-- 
new-- 
PagedResult-- 
<-- 
TaskDto-- &
>--& '
{.. 	
Items// 
=// 
_mapper// 
.// 
Map// 
<//  
IEnumerable//  +
<//+ ,
TaskDto//, 3
>//3 4
>//4 5
(//5 6
tasks//6 ;
)//; <
,//< =

TotalCount00 
=00 
allTasks00 !
.00! "
Count00" '
(00' (
)00( )
,00) *

PageNumber11 
=11 

pageNumber11 #
,11# $
PageSize22 
=22 
pageSize22 
}33 	
;33	 

}44 
public66 

async66 
Task66 
<66 
PagedResult66 !
<66! "
TaskDto66" )
>66) *
>66* +!
GetTasksByStatusAsync66, A
(66A B
string66B H
status66I O
,66O P
int66Q T

pageNumber66U _
=66` a
$num66b c
,66c d
int66e h
pageSize66i q
=66r s
$num66t v
)66v w
{77 
if88 

(88 
!88 
Enum88 
.88 
TryParse88 
<88 

TaskStatus88 %
>88% &
(88& '
status88' -
,88- .
true88/ 3
,883 4
out885 8
var889 <

taskStatus88= G
)88G H
)88H I
throw99 
new99 
ValidationException99 )
(99) *
$str99* E
)99E F
;99F G
var;; 
tasks;; 
=;; 
await;; 
_unitOfWork;; %
.;;% &
Tasks;;& +
.;;+ ,
GetByStatusAsync;;, <
(;;< =

taskStatus;;= G
);;G H
;;;H I
var<< 

pagedTasks<< 
=<< 
tasks<< 
.== 
OrderByDescending== 
(== 
t==  
=>==! #
t==$ %
.==% &
	CreatedAt==& /
)==/ 0
.>> 
Skip>> 
(>> 
(>> 

pageNumber>> 
->> 
$num>>  !
)>>! "
*>># $
pageSize>>% -
)>>- .
.?? 
Take?? 
(?? 
pageSize?? 
)?? 
;?? 
returnAA 
newAA 
PagedResultAA 
<AA 
TaskDtoAA &
>AA& '
{BB 	
ItemsCC 
=CC 
_mapperCC 
.CC 
MapCC 
<CC  
IEnumerableCC  +
<CC+ ,
TaskDtoCC, 3
>CC3 4
>CC4 5
(CC5 6

pagedTasksCC6 @
)CC@ A
,CCA B

TotalCountDD 
=DD 
tasksDD 
.DD 
CountDD $
(DD$ %
)DD% &
,DD& '

PageNumberEE 
=EE 

pageNumberEE #
,EE# $
PageSizeFF 
=FF 
pageSizeFF 
}GG 	
;GG	 

}HH 
publicJJ 

asyncJJ 
TaskJJ 
<JJ 
PagedResultJJ !
<JJ! "
TaskDtoJJ" )
>JJ) *
>JJ* +#
GetTasksByAssigneeAsyncJJ, C
(JJC D
stringJJD J
assigneeJJK S
,JJS T
intJJU X

pageNumberJJY c
=JJd e
$numJJf g
,JJg h
intJJi l
pageSizeJJm u
=JJv w
$numJJx z
)JJz {
{KK 
varLL 
tasksLL 
=LL 
awaitLL 
_unitOfWorkLL %
.LL% &
TasksLL& +
.LL+ ,
GetByAssigneeAsyncLL, >
(LL> ?
assigneeLL? G
)LLG H
;LLH I
varMM 

pagedTasksMM 
=MM 
tasksMM 
.NN 
OrderByDescendingNN 
(NN 
tNN  
=>NN! #
tNN$ %
.NN% &
	CreatedAtNN& /
)NN/ 0
.OO 
SkipOO 
(OO 
(OO 

pageNumberOO 
-OO 
$numOO  !
)OO! "
*OO# $
pageSizeOO% -
)OO- .
.PP 
TakePP 
(PP 
pageSizePP 
)PP 
;PP 
returnRR 
newRR 
PagedResultRR 
<RR 
TaskDtoRR &
>RR& '
{SS 	
ItemsTT 
=TT 
_mapperTT 
.TT 
MapTT 
<TT  
IEnumerableTT  +
<TT+ ,
TaskDtoTT, 3
>TT3 4
>TT4 5
(TT5 6

pagedTasksTT6 @
)TT@ A
,TTA B

TotalCountUU 
=UU 
tasksUU 
.UU 
CountUU $
(UU$ %
)UU% &
,UU& '

PageNumberVV 
=VV 

pageNumberVV #
,VV# $
PageSizeWW 
=WW 
pageSizeWW 
}XX 	
;XX	 

}YY 
public[[ 

async[[ 
Task[[ 
<[[ 
TaskDto[[ 
>[[ 
CreateTaskAsync[[ .
([[. /
CreateTaskDto[[/ <
dto[[= @
)[[@ A
{\\ 

_validator]] 
.]]  
ValidateTaskCreation]] '
(]]' (
dto]]( +
.]]+ ,
Title]], 1
,]]1 2
dto]]3 6
.]]6 7
EstimatedHours]]7 E
,]]E F
dto]]G J
.]]J K
	ProjectId]]K T
)]]T U
;]]U V
var__ 
project__ 
=__ 
await__ 
_unitOfWork__ '
.__' (
Projects__( 0
.__0 1
GetByIdAsync__1 =
(__= >
dto__> A
.__A B
	ProjectId__B K
)__K L
??`` 
throw`` 
new`` 
NotFoundException`` *
(``* +
$str``+ 4
,``4 5
dto``6 9
.``9 :
	ProjectId``: C
)``C D
;``D E
varbb 
taskbb 
=bb 
_mapperbb 
.bb 
Mapbb 
<bb 
TaskItembb '
>bb' (
(bb( )
dtobb) ,
)bb, -
;bb- .
ifdd 

(dd 
!dd 
Enumdd 
.dd 
TryParsedd 
<dd 
TaskPrioritydd '
>dd' (
(dd( )
dtodd) ,
.dd, -
Prioritydd- 5
,dd5 6
truedd7 ;
,dd; <
outdd= @
varddA D
priorityddE M
)ddM N
)ddN O
priorityee 
=ee 
TaskPriorityee #
.ee# $
Mediumee$ *
;ee* +
taskgg 
.gg 
Prioritygg 
=gg 
prioritygg  
;gg  !

_validatorii 
.ii  
ValidateTaskAdditionii '
(ii' (
projectii( /
,ii/ 0
taskii1 5
)ii5 6
;ii6 7
awaitkk 
_unitOfWorkkk 
.kk 
Taskskk 
.kk  
AddAsynckk  (
(kk( )
taskkk) -
)kk- .
;kk. /
awaitll 
_unitOfWorkll 
.ll 
SaveChangesAsyncll *
(ll* +
)ll+ ,
;ll, -
returnnn 
_mappernn 
.nn 
Mapnn 
<nn 
TaskDtonn "
>nn" #
(nn# $
tasknn$ (
)nn( )
;nn) *
}oo 
publicqq 

asyncqq 
Taskqq 
<qq 
TaskDtoqq 
>qq !
UpdateTaskStatusAsyncqq 4
(qq4 5
intqq5 8
taskIdqq9 ?
,qq? @
UpdateTaskStatusDtoqqA T
dtoqqU X
)qqX Y
{rr 
varss 
taskss 
=ss 
awaitss 
_unitOfWorkss $
.ss$ %
Tasksss% *
.ss* +
GetByIdAsyncss+ 7
(ss7 8
taskIdss8 >
)ss> ?
??tt 
throwtt 
newtt 
NotFoundExceptiontt *
(tt* +
$strtt+ 1
,tt1 2
taskIdtt3 9
)tt9 :
;tt: ;
ifvv 

(vv 
!vv 
Enumvv 
.vv 
TryParsevv 
<vv 
ProjectTrackervv )
.vv) *
Domainvv* 0
.vv0 1
Enumsvv1 6
.vv6 7

TaskStatusvv7 A
>vvA B
(vvB C
dtovvC F
.vvF G
StatusvvG M
,vvM N
truevvO S
,vvS T
outvvU X
varvvY \
	newStatusvv] f
)vvf g
)vvg h
throwww 
newww 
ValidationExceptionww )
(ww) *
$strww* E
)wwE F
;wwF G

_validatoryy 
.yy $
ValidateTaskStatusChangeyy +
(yy+ ,
taskyy, 0
,yy0 1
	newStatusyy2 ;
)yy; <
;yy< =
if{{ 

({{ 
	newStatus{{ 
=={{ 
ProjectTracker{{ '
.{{' (
Domain{{( .
.{{. /
Enums{{/ 4
.{{4 5

TaskStatus{{5 ?
.{{? @
Done{{@ D
){{D E
{|| 	

_validator}} 
.}} "
ValidateTaskCompletion}} -
(}}- .
task}}. 2
,}}2 3
dto}}4 7
.}}7 8
ActualHours}}8 C
??}}D F
$num}}G H
)}}H I
;}}I J
task~~ 
.~~ 
MarkAsCompleted~~  
(~~  !
dto~~! $
.~~$ %
ActualHours~~% 0
??~~1 3
$num~~4 5
)~~5 6
;~~6 7
} 	
else
ÄÄ 
if
ÄÄ 
(
ÄÄ 
	newStatus
ÄÄ 
==
ÄÄ 
ProjectTracker
ÄÄ ,
.
ÄÄ, -
Domain
ÄÄ- 3
.
ÄÄ3 4
Enums
ÄÄ4 9
.
ÄÄ9 :

TaskStatus
ÄÄ: D
.
ÄÄD E

InProgress
ÄÄE O
)
ÄÄO P
{
ÅÅ 	
task
ÇÇ 
.
ÇÇ 
MarkAsInProgress
ÇÇ !
(
ÇÇ! "
)
ÇÇ" #
;
ÇÇ# $
}
ÉÉ 	
else
ÑÑ 
if
ÑÑ 
(
ÑÑ 
	newStatus
ÑÑ 
==
ÑÑ 
ProjectTracker
ÑÑ ,
.
ÑÑ, -
Domain
ÑÑ- 3
.
ÑÑ3 4
Enums
ÑÑ4 9
.
ÑÑ9 :

TaskStatus
ÑÑ: D
.
ÑÑD E
Blocked
ÑÑE L
)
ÑÑL M
{
ÖÖ 	
if
ÜÜ 
(
ÜÜ 
string
ÜÜ 
.
ÜÜ  
IsNullOrWhiteSpace
ÜÜ )
(
ÜÜ) *
dto
ÜÜ* -
.
ÜÜ- .
BlockedReason
ÜÜ. ;
)
ÜÜ; <
)
ÜÜ< =
throw
áá 
new
áá !
ValidationException
áá -
(
áá- .
$str
áá. O
)
ááO P
;
ááP Q
task
àà 
.
àà 
MarkAsBlocked
àà 
(
àà 
dto
àà "
.
àà" #
BlockedReason
àà# 0
)
àà0 1
;
àà1 2
}
ââ 	
await
ãã 
_unitOfWork
ãã 
.
ãã 
Tasks
ãã 
.
ãã  
UpdateAsync
ãã  +
(
ãã+ ,
task
ãã, 0
)
ãã0 1
;
ãã1 2
await
åå 
_unitOfWork
åå 
.
åå 
SaveChangesAsync
åå *
(
åå* +
)
åå+ ,
;
åå, -
return
éé 
_mapper
éé 
.
éé 
Map
éé 
<
éé 
TaskDto
éé "
>
éé" #
(
éé# $
task
éé$ (
)
éé( )
;
éé) *
}
èè 
public
ëë 

async
ëë 
Task
ëë 
DeleteTaskAsync
ëë %
(
ëë% &
int
ëë& )
id
ëë* ,
)
ëë, -
{
íí 
var
ìì 
task
ìì 
=
ìì 
await
ìì 
_unitOfWork
ìì $
.
ìì$ %
Tasks
ìì% *
.
ìì* +
GetByIdAsync
ìì+ 7
(
ìì7 8
id
ìì8 :
)
ìì: ;
??
îî 
throw
îî 
new
îî 
NotFoundException
îî *
(
îî* +
$str
îî+ 1
,
îî1 2
id
îî3 5
)
îî5 6
;
îî6 7
await
ññ 
_unitOfWork
ññ 
.
ññ 
Tasks
ññ 
.
ññ  
DeleteAsync
ññ  +
(
ññ+ ,
id
ññ, .
)
ññ. /
;
ññ/ 0
await
óó 
_unitOfWork
óó 
.
óó 
SaveChangesAsync
óó *
(
óó* +
)
óó+ ,
;
óó, -
}
òò 
}ôô É[
]D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\Services\ProjectService.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
Services% -
;- .
public 
class 
ProjectService 
: 
IProjectService -
{ 
private 
readonly 
IUnitOfWork  
_unitOfWork! ,
;, -
private 
readonly 
IMapper 
_mapper $
;$ %
private 
readonly 
IProjectValidator &

_validator' 1
;1 2
public 

ProjectService 
( 
IUnitOfWork %

unitOfWork& 0
,0 1
IMapper2 9
mapper: @
,@ A
IProjectValidatorB S
	validatorT ]
)] ^
{ 
_unitOfWork 
= 

unitOfWork  
??! #
throw$ )
new* -!
ArgumentNullException. C
(C D
nameofD J
(J K

unitOfWorkK U
)U V
)V W
;W X
_mapper 
= 
mapper 
?? 
throw !
new" %!
ArgumentNullException& ;
(; <
nameof< B
(B C
mapperC I
)I J
)J K
;K L

_validator 
= 
	validator 
?? !
throw" '
new( +!
ArgumentNullException, A
(A B
nameofB H
(H I
	validatorI R
)R S
)S T
;T U
} 
public 

async 
Task 
< 

ProjectDto  
?  !
>! "
GetProjectAsync# 2
(2 3
int3 6
id7 9
)9 :
{ 
var   
project   
=   
await   
_unitOfWork   '
.  ' (
Projects  ( 0
.  0 1
GetByIdAsync  1 =
(  = >
id  > @
)  @ A
;  A B
if!! 

(!! 
project!! 
==!! 
null!! 
)!! 
throw"" 
new"" 
NotFoundException"" '
(""' (
$str""( 1
,""1 2
id""3 5
)""5 6
;""6 7
return$$ 
_mapper$$ 
.$$ 
Map$$ 
<$$ 

ProjectDto$$ %
>$$% &
($$& '
project$$' .
)$$. /
;$$/ 0
}%% 
public'' 

async'' 
Task'' 
<'' 
PagedResult'' !
<''! "

ProjectDto''" ,
>'', -
>''- .
GetAllProjectsAsync''/ B
(''B C
int''C F

pageNumber''G Q
=''R S
$num''T U
,''U V
int''W Z
pageSize''[ c
=''d e
$num''f h
)''h i
{(( 
var)) 
projects)) 
=)) 
await)) 
_unitOfWork)) (
.))( )
Projects))) 1
.))1 2
GetPagedAsync))2 ?
())? @

pageNumber))@ J
,))J K
pageSize))L T
)))T U
;))U V
var** 
allProjects** 
=** 
await** 
_unitOfWork**  +
.**+ ,
Projects**, 4
.**4 5
GetAllAsync**5 @
(**@ A
)**A B
;**B C
return,, 
new,, 
PagedResult,, 
<,, 

ProjectDto,, )
>,,) *
{-- 	
Items.. 
=.. 
_mapper.. 
... 
Map.. 
<..  
IEnumerable..  +
<..+ ,

ProjectDto.., 6
>..6 7
>..7 8
(..8 9
projects..9 A
)..A B
,..B C

TotalCount// 
=// 
allProjects// $
.//$ %
Count//% *
(//* +
)//+ ,
,//, -

PageNumber00 
=00 

pageNumber00 #
,00# $
PageSize11 
=11 
pageSize11 
}22 	
;22	 

}33 
public55 

async55 
Task55 
<55 
PagedResult55 !
<55! "

ProjectDto55" ,
>55, -
>55- .$
GetProjectsByStatusAsync55/ G
(55G H
string55H N
status55O U
,55U V
int55W Z

pageNumber55[ e
=55f g
$num55h i
,55i j
int55k n
pageSize55o w
=55x y
$num55z |
)55| }
{66 
if77 

(77 
!77 
Enum77 
.77 
TryParse77 
<77 
ProjectStatus77 (
>77( )
(77) *
status77* 0
,770 1
true772 6
,776 7
out778 ;
var77< ?
projectStatus77@ M
)77M N
)77N O
throw88 
new88 
ValidationException88 )
(88) *
$str88* F
)88F G
;88G H
var:: 
projects:: 
=:: 
await:: 
_unitOfWork:: (
.::( )
Projects::) 1
.::1 2
GetByStatusAsync::2 B
(::B C
projectStatus::C P
)::P Q
;::Q R
var;; 
pagedProjects;; 
=;; 
projects;; $
.<< 
OrderByDescending<< 
(<< 
p<<  
=><<! #
p<<$ %
.<<% &
	CreatedAt<<& /
)<</ 0
.== 
Skip== 
(== 
(== 

pageNumber== 
-== 
$num==  !
)==! "
*==# $
pageSize==% -
)==- .
.>> 
Take>> 
(>> 
pageSize>> 
)>> 
;>> 
return@@ 
new@@ 
PagedResult@@ 
<@@ 

ProjectDto@@ )
>@@) *
{AA 	
ItemsBB 
=BB 
_mapperBB 
.BB 
MapBB 
<BB  
IEnumerableBB  +
<BB+ ,

ProjectDtoBB, 6
>BB6 7
>BB7 8
(BB8 9
pagedProjectsBB9 F
)BBF G
,BBG H

TotalCountCC 
=CC 
projectsCC !
.CC! "
CountCC" '
(CC' (
)CC( )
,CC) *

PageNumberDD 
=DD 

pageNumberDD #
,DD# $
PageSizeEE 
=EE 
pageSizeEE 
}FF 	
;FF	 

}GG 
publicII 

asyncII 
TaskII 
<II 

ProjectDtoII  
>II  !
CreateProjectAsyncII" 4
(II4 5
CreateProjectDtoII5 E
dtoIIF I
)III J
{JJ 

_validatorKK 
.KK #
ValidateProjectCreationKK *
(KK* +
dtoKK+ .
.KK. /
NameKK/ 3
,KK3 4
dtoKK5 8
.KK8 9
	StartDateKK9 B
,KKB C
dtoKKD G
.KKG H
EndDateKKH O
,KKO P
dtoKKQ T
.KKT U
BudgetKKU [
)KK[ \
;KK\ ]
varMM 
projectMM 
=MM 
_mapperMM 
.MM 
MapMM !
<MM! "
ProjectMM" )
>MM) *
(MM* +
dtoMM+ .
)MM. /
;MM/ 0
awaitNN 
_unitOfWorkNN 
.NN 
ProjectsNN "
.NN" #
AddAsyncNN# +
(NN+ ,
projectNN, 3
)NN3 4
;NN4 5
awaitOO 
_unitOfWorkOO 
.OO 
SaveChangesAsyncOO *
(OO* +
)OO+ ,
;OO, -
returnQQ 
_mapperQQ 
.QQ 
MapQQ 
<QQ 

ProjectDtoQQ %
>QQ% &
(QQ& '
projectQQ' .
)QQ. /
;QQ/ 0
}RR 
publicTT 

asyncTT 
TaskTT 
<TT 

ProjectDtoTT  
>TT  !
UpdateProjectAsyncTT" 4
(TT4 5
intTT5 8
idTT9 ;
,TT; <
CreateProjectDtoTT= M
dtoTTN Q
)TTQ R
{UU 
varVV 
projectVV 
=VV 
awaitVV 
_unitOfWorkVV '
.VV' (
ProjectsVV( 0
.VV0 1
GetByIdAsyncVV1 =
(VV= >
idVV> @
)VV@ A
??WW 
throwWW 
newWW 
NotFoundExceptionWW *
(WW* +
$strWW+ 4
,WW4 5
idWW6 8
)WW8 9
;WW9 :

_validatorYY 
.YY !
ValidateProjectUpdateYY (
(YY( )
projectYY) 0
)YY0 1
;YY1 2
project[[ 
.[[ 
UpdateFromData[[ 
([[ 
dto[[ "
.[[" #
Name[[# '
,[[' (
dto[[) ,
.[[, -
Description[[- 8
,[[8 9
dto[[: =
.[[= >
	StartDate[[> G
,[[G H
dto[[I L
.[[L M
EndDate[[M T
,[[T U
dto[[V Y
.[[Y Z
Budget[[Z `
)[[` a
;[[a b
await\\ 
_unitOfWork\\ 
.\\ 
Projects\\ "
.\\" #
UpdateAsync\\# .
(\\. /
project\\/ 6
)\\6 7
;\\7 8
await]] 
_unitOfWork]] 
.]] 
SaveChangesAsync]] *
(]]* +
)]]+ ,
;]], -
return__ 
_mapper__ 
.__ 
Map__ 
<__ 

ProjectDto__ %
>__% &
(__& '
project__' .
)__. /
;__/ 0
}`` 
publicbb 

asyncbb 
Taskbb 
DeleteProjectAsyncbb (
(bb( )
intbb) ,
idbb- /
)bb/ 0
{cc 
vardd 
projectdd 
=dd 
awaitdd 
_unitOfWorkdd '
.dd' (
Projectsdd( 0
.dd0 1
GetByIdAsyncdd1 =
(dd= >
iddd> @
)dd@ A
??ee 
throwee 
newee 
NotFoundExceptionee *
(ee* +
$stree+ 4
,ee4 5
idee6 8
)ee8 9
;ee9 :
awaitgg 
_unitOfWorkgg 
.gg 
Projectsgg "
.gg" #
DeleteAsyncgg# .
(gg. /
idgg/ 1
)gg1 2
;gg2 3
awaithh 
_unitOfWorkhh 
.hh 
SaveChangesAsynchh *
(hh* +
)hh+ ,
;hh, -
}ii 
publickk 

asynckk 
Taskkk 
<kk 
IEnumerablekk !
<kk! "
stringkk" (
>kk( )
>kk) *$
GetProjectAnomaliesAsynckk+ C
(kkC D
intkkD G
	projectIdkkH Q
)kkQ R
{ll 
varmm 
projectmm 
=mm 
awaitmm 
_unitOfWorkmm '
.mm' (
Projectsmm( 0
.mm0 1
GetByIdAsyncmm1 =
(mm= >
	projectIdmm> G
)mmG H
??nn 
thrownn 
newnn 
NotFoundExceptionnn *
(nn* +
$strnn+ 4
,nn4 5
	projectIdnn6 ?
)nn? @
;nn@ A
returnpp 
projectpp 
.pp 
GetAnomalyMessagespp )
(pp) *
)pp* +
;pp+ ,
}qq 
}rr ∞
]D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\Mappings\MappingProfile.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
Mappings% -
;- .
public 
class 
MappingProfile 
: 
Profile %
{ 
public 

MappingProfile 
( 
) 
{ 
	CreateMap 
< 
Project 
, 

ProjectDto %
>% &
(& '
)' (
. 
	ForMember 
( 
dest 
=> 
dest #
.# $
Status$ *
,* +
opt, /
=>0 2
opt 
. 
MapFrom 
( 
src 
=>  "
src# &
.& '
Status' -
.- .
ToString. 6
(6 7
)7 8
)8 9
)9 :
. 

ReverseMap 
( 
) 
; 
	CreateMap 
< 
CreateProjectDto "
," #
Project$ +
>+ ,
(, -
)- .
;. /
	CreateMap 
< 
TaskItem 
, 
TaskDto #
># $
($ %
)% &
. 
	ForMember 
( 
dest 
=> 
dest #
.# $
Status$ *
,* +
opt, /
=>0 2
opt 
. 
MapFrom 
( 
src 
=>  "
src# &
.& '
Status' -
.- .
ToString. 6
(6 7
)7 8
)8 9
)9 :
. 
	ForMember 
( 
dest 
=> 
dest #
.# $
Priority$ ,
,, -
opt. 1
=>2 4
opt 
. 
MapFrom 
( 
src 
=>  "
src# &
.& '
Priority' /
./ 0
ToString0 8
(8 9
)9 :
): ;
); <
.   

ReverseMap   
(   
)   
;   
	CreateMap"" 
<"" 
CreateTaskDto"" 
,""  
TaskItem""! )
>"") *
(""* +
)""+ ,
.## 
	ForMember## 
(## 
dest## 
=>## 
dest## #
.### $
Priority##$ ,
,##, -
opt##. 1
=>##2 4
opt$$ 
.$$ 
MapFrom$$ 
($$ 
src$$ 
=>$$  "
Enum$$# '
.$$' (
Parse$$( -
<$$- .
TaskPriority$$. :
>$$: ;
($$; <
src$$< ?
.$$? @
Priority$$@ H
)$$H I
)$$I J
)$$J K
;$$K L
	CreateMap&& 
<&& 
UpdateTaskStatusDto&& %
,&&% &
TaskItem&&' /
>&&/ 0
(&&0 1
)&&1 2
;&&2 3
}'' 
}(( ´
]D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\Interfaces\ITaskService.cs
	namespace		 	
ProjectTracker		
 
.		 
Application		 $
.		$ %

Interfaces		% /
;		/ 0
public 
	interface 
ITaskService 
{ 
Task 
< 	
TaskDto	 
? 
> 
GetTaskAsync 
(  
int  #
id$ &
)& '
;' (
Task 
< 	
PagedResult	 
< 
TaskDto 
> 
> "
GetTasksByProjectAsync 5
(5 6
int6 9
	projectId: C
,C D
intE H

pageNumberI S
=T U
$numV W
,W X
intY \
pageSize] e
=f g
$numh j
)j k
;k l
Task 
< 	
PagedResult	 
< 
TaskDto 
> 
> !
GetTasksByStatusAsync 4
(4 5
string5 ;
status< B
,B C
intD G

pageNumberH R
=S T
$numU V
,V W
intX [
pageSize\ d
=e f
$numg i
)i j
;j k
Task 
< 	
PagedResult	 
< 
TaskDto 
> 
> #
GetTasksByAssigneeAsync 6
(6 7
string7 =
assignee> F
,F G
intH K

pageNumberL V
=W X
$numY Z
,Z [
int\ _
pageSize` h
=i j
$numk m
)m n
;n o
Task 
< 	
TaskDto	 
> 
CreateTaskAsync !
(! "
CreateTaskDto" /
dto0 3
)3 4
;4 5
Task 
< 	
TaskDto	 
> !
UpdateTaskStatusAsync '
(' (
int( +
taskId, 2
,2 3
UpdateTaskStatusDto4 G
dtoH K
)K L
;L M
Task 
DeleteTaskAsync	 
( 
int 
id 
)  
;  !
} Ÿ
`D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\Interfaces\IProjectService.cs
	namespace		 	
ProjectTracker		
 
.		 
Application		 $
.		$ %

Interfaces		% /
;		/ 0
public 
	interface 
IProjectService  
{ 
Task 
< 	

ProjectDto	 
? 
> 
GetProjectAsync %
(% &
int& )
id* ,
), -
;- .
Task 
< 	
PagedResult	 
< 

ProjectDto 
>  
>  !
GetAllProjectsAsync" 5
(5 6
int6 9

pageNumber: D
=E F
$numG H
,H I
intJ M
pageSizeN V
=W X
$numY [
)[ \
;\ ]
Task 
< 	
PagedResult	 
< 

ProjectDto 
>  
>  !$
GetProjectsByStatusAsync" :
(: ;
string; A
statusB H
,H I
intJ M

pageNumberN X
=Y Z
$num[ \
,\ ]
int^ a
pageSizeb j
=k l
$numm o
)o p
;p q
Task 
< 	

ProjectDto	 
> 
CreateProjectAsync '
(' (
CreateProjectDto( 8
dto9 <
)< =
;= >
Task 
< 	

ProjectDto	 
> 
UpdateProjectAsync '
(' (
int( +
id, .
,. /
CreateProjectDto0 @
dtoA D
)D E
;E F
Task 
DeleteProjectAsync	 
( 
int 
id  "
)" #
;# $
Task 
< 	
IEnumerable	 
< 
string 
> 
> $
GetProjectAnomaliesAsync 6
(6 7
int7 :
	projectId; D
)D E
;E F
} ˜
^D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\UpdateTaskStatusDto.cs
	namespace		 	
ProjectTracker		
 
.		 
Application		 $
.		$ %
DTOs		% )
;		) *
public 
class 
UpdateTaskStatusDto  
{ 
[ 
Required 
] 
public 

string 
Status 
{ 
get 
; 
set  #
;# $
}% &
=' (
string) /
./ 0
Empty0 5
;5 6
public 

decimal 
? 
ActualHours 
{  !
get" %
;% &
set' *
;* +
}, -
[ 
StringLength 
( 
$num 
) 
] 
public 

string 
BlockedReason 
{  !
get" %
;% &
set' *
;* +
}, -
=. /
string0 6
.6 7
Empty7 <
;< =
} ’
RD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\TaskDto.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
DTOs% )
;) *
public		 
class		 
TaskDto		 
{

 
public 

int 
Id 
{ 
get 
; 
set 
; 
} 
public 

int 
	ProjectId 
{ 
get 
; 
set  #
;# $
}% &
public 

string 
Title 
{ 
get 
; 
set "
;" #
}$ %
=& '
string( .
.. /
Empty/ 4
;4 5
public 

string 
Description 
{ 
get  #
;# $
set% (
;( )
}* +
=, -
string. 4
.4 5
Empty5 :
;: ;
public 

decimal 
EstimatedHours !
{" #
get$ '
;' (
set) ,
;, -
}. /
public 

decimal 
? 
ActualHours 
{  !
get" %
;% &
set' *
;* +
}, -
public 

string 
Status 
{ 
get 
; 
set  #
;# $
}% &
=' (
string) /
./ 0
Empty0 5
;5 6
public 

string 
Priority 
{ 
get  
;  !
set" %
;% &
}' (
=) *
string+ 1
.1 2
Empty2 7
;7 8
public 

string 

AssignedTo 
{ 
get "
;" #
set$ '
;' (
}) *
=+ ,
$str- 9
;9 :
public 

bool 

IsOvertime 
{ 
get  
;  !
set" %
;% &
}' (
public 

DateTime 
	CreatedAt 
{ 
get  #
;# $
set% (
;( )
}* +
public 

DateTime 
? 
CompletedAt  
{! "
get# &
;& '
set( +
;+ ,
}- .
public 

DateTime 
? 
	UpdatedAt 
{  
get! $
;$ %
set& )
;) *
}+ ,
} ó
UD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\ProjectDto.cs
	namespace		 	
ProjectTracker		
 
.		 
Application		 $
.		$ %
DTOs		% )
;		) *
public 
class 

ProjectDto 
{ 
public 

int 
Id 
{ 
get 
; 
set 
; 
} 
public 

string 
Name 
{ 
get 
; 
set !
;! "
}# $
=% &
string' -
.- .
Empty. 3
;3 4
public 

string 
Description 
{ 
get  #
;# $
set% (
;( )
}* +
=, -
string. 4
.4 5
Empty5 :
;: ;
public 

DateTime 
	StartDate 
{ 
get  #
;# $
set% (
;( )
}* +
public 

DateTime 
EndDate 
{ 
get !
;! "
set# &
;& '
}( )
public 

decimal 
Budget 
{ 
get 
;  
set! $
;$ %
}& '
public 

string 
Status 
{ 
get 
; 
set  #
;# $
}% &
=' (
ProjectStatus) 6
.6 7
Active7 =
.= >
ToString> F
(F G
)G H
;H I
public 

decimal 
Progress 
{ 
get !
;! "
set# &
;& '
}( )
public 

decimal 
Velocity 
{ 
get !
;! "
set# &
;& '
}( )
public 

List 
< 
string 
> 
	Anomalies !
{" #
get$ '
;' (
set) ,
;, -
}. /
=0 1
new2 5
(5 6
)6 7
;7 8
public 

int 
	TaskCount 
{ 
get 
; 
set  #
;# $
}% &
public 

int 
CompletedTaskCount !
{" #
get$ '
;' (
set) ,
;, -
}. /
public 

DateTime 
	CreatedAt 
{ 
get  #
;# $
set% (
;( )
}* +
public 

DateTime 
? 
	UpdatedAt 
{  
get! $
;$ %
set& )
;) *
}+ ,
} ≤
[D:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\CreateProjectDto.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
DTOs% )
;) *
public

 
class

 
CreateProjectDto

 
{ 
[ 
Required 
( 
ErrorMessage 
= 
$str :
): ;
]; <
[ 
StringLength 
( 
$num 
, 
MinimumLength $
=% &
$num' (
)( )
]) *
public 

string 
Name 
{ 
get 
; 
set !
;! "
}# $
=% &
string' -
.- .
Empty. 3
;3 4
[ 
StringLength 
( 
$num 
) 
] 
public 

string 
Description 
{ 
get  #
;# $
set% (
;( )
}* +
=, -
string. 4
.4 5
Empty5 :
;: ;
[ 
Required 
] 
public 

DateTime 
	StartDate 
{ 
get  #
;# $
set% (
;( )
}* +
[ 
Required 
] 
public 

DateTime 
EndDate 
{ 
get !
;! "
set# &
;& '
}( )
[ 
Range 

(
 
$num 
, 
double 
. 
MaxValue 
) 
] 
public 

decimal 
Budget 
{ 
get 
;  
set! $
;$ %
}& '
} ¡
VD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\PagedResult.cs
	namespace 	
ProjectTracker
 
. 
Application $
.$ %
DTOs% )
;) *
public		 
class		 
PagedResult		 
<		 
T		 
>		 
{

 
public 

IEnumerable 
< 
T 
> 
Items 
{  !
get" %
;% &
set' *
;* +
}, -
=. /
new0 3
List4 8
<8 9
T9 :
>: ;
(; <
)< =
;= >
public 

int 

TotalCount 
{ 
get 
;  
set! $
;$ %
}& '
public 

int 

PageNumber 
{ 
get 
;  
set! $
;$ %
}& '
public 

int 
PageSize 
{ 
get 
; 
set "
;" #
}$ %
public 

int 

TotalPages 
=> 
( 

TotalCount (
+) *
PageSize+ 3
-4 5
$num6 7
)7 8
/9 :
PageSize; C
;C D
public 

bool 
HasPreviousPage 
=>  "

PageNumber# -
>. /
$num0 1
;1 2
public 

bool 
HasNextPage 
=> 

PageNumber )
<* +

TotalPages, 6
;6 7
} ï
XD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DTOs\CreateTaskDto.cs
	namespace		 	
ProjectTracker		
 
.		 
Application		 $
.		$ %
DTOs		% )
;		) *
public 
class 
CreateTaskDto 
{ 
[ 
Required 
] 
public 

int 
	ProjectId 
{ 
get 
; 
set  #
;# $
}% &
[ 
Required 
] 
[ 
StringLength 
( 
$num 
, 
MinimumLength $
=% &
$num' (
)( )
]) *
public 

string 
Title 
{ 
get 
; 
set "
;" #
}$ %
=& '
string( .
.. /
Empty/ 4
;4 5
[ 
StringLength 
( 
$num 
) 
] 
public 

string 
Description 
{ 
get  #
;# $
set% (
;( )
}* +
=, -
string. 4
.4 5
Empty5 :
;: ;
[ 
Range 

(
 
$num 
, 
$num 
) 
] 
public 

decimal 
EstimatedHours !
{" #
get$ '
;' (
set) ,
;, -
}. /
[ 
Required 
] 
public 

string 
Priority 
{ 
get  
;  !
set" %
;% &
}' (
=) *
$str+ 3
;3 4
[ 
StringLength 
( 
$num 
) 
] 
public 

string 

AssignedTo 
{ 
get "
;" #
set$ '
;' (
}) *
=+ ,
$str- 9
;9 :
} –	
YD:\projets\tests\netcore\ProjectTracker\ProjectTracker.Application\DependencyInjection.cs
	namespace 	
ProjectTracker
 
. 
Application $
;$ %
public 
static 
class 
DependencyInjection '
{ 
public 

static 
IServiceCollection $
AddApplication% 3
(3 4
this4 8
IServiceCollection9 K
servicesL T
)T U
{ 
services 
. 
	AddScoped 
< 
IProjectService *
,* +
ProjectService, :
>: ;
(; <
)< =
;= >
services 
. 
	AddScoped 
< 
ITaskService '
,' (
TaskService) 4
>4 5
(5 6
)6 7
;7 8
services 
. 
AddAutoMapper 
( 
typeof %
(% &
MappingProfile& 4
)4 5
.5 6
Assembly6 >
)> ?
;? @
return 
services 
; 
} 
} 